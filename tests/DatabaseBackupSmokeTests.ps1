param(
    [string]$BuildDirectory = (Join-Path $PSScriptRoot "..\bin\Debug")
)

$ErrorActionPreference = "Stop"
$buildPath = (Resolve-Path -LiteralPath $BuildDirectory).Path
$testDirectory = Join-Path $env:TEMP ("emlakci-backup-test-" + [Guid]::NewGuid().ToString("N"))
[void][IO.Directory]::CreateDirectory($testDirectory)

try {
    $sqlitePath = Join-Path $buildPath "System.Data.SQLite.dll"
    $applicationPath = Join-Path $buildPath "emlakci.exe"
    if (-not (Test-Path -LiteralPath $sqlitePath) -or -not (Test-Path -LiteralPath $applicationPath)) {
        throw "Build output is missing. Build emlakci.csproj before running this test."
    }

    [void][Reflection.Assembly]::LoadFrom($sqlitePath)
    $application = [Reflection.Assembly]::LoadFrom($applicationPath)
    $databaseType = $application.GetType("emlakci.Data.Database")
    $databasePath = Join-Path $testDirectory "live.db"
    $databaseType.GetField("DbPath").SetValue($null, $databasePath)
    [void]$databaseType.GetMethod("Initialize").Invoke($null, [object[]]@())

    $districtService = [Activator]::CreateInstance($application.GetType("emlakci.Services.DistrictService"))
    $district = $districtService.GetAll()[0]
    $neighborhood = $districtService.GetNeighborhoods($district.Id)[0]
    $apartmentType = $application.GetType("emlakci.Models.Apartment")
    $apartment = [Activator]::CreateInstance($apartmentType)
    $apartmentType.GetProperty("Title").SetValue($apartment, "Backup test listing", $null)
    $apartmentType.GetProperty("Price").SetValue($apartment, [decimal]100000, $null)
    $apartmentType.GetProperty("DistrictId").SetValue($apartment, $district.Id, $null)
    $apartmentType.GetProperty("NeighborhoodId").SetValue($apartment, $neighborhood.Id, $null)

    $apartmentService = [Activator]::CreateInstance($application.GetType("emlakci.Services.ApartmentService"))
    $emptyPaths = New-Object "System.Collections.Generic.List[string]"
    $addArguments = [Array]::CreateInstance([object], 2)
    $addArguments.SetValue($apartment, 0)
    $addArguments.SetValue($emptyPaths, 1)
    $apartmentId = $apartmentService.GetType().GetMethod("AddApartment").Invoke($apartmentService, $addArguments)

    $connection = $databaseType.GetMethod("GetConnection").Invoke($null, [object[]]@())
    try {
        $command = $connection.CreateCommand()
        try {
            $command.CommandText = "INSERT INTO ApartmentImages (ApartmentId, ImagePath, ImageData) VALUES (@id, 'legacy-image.png', NULL)"
            [void]$command.Parameters.AddWithValue("@id", $apartmentId)
            [void]$command.ExecuteNonQuery()
        }
        finally {
            $command.Dispose()
        }
    }
    finally {
        $connection.Dispose()
    }

    Add-Type -AssemblyName System.Drawing
    $imagePath = Join-Path $testDirectory "image.png"
    $secondImagePath = Join-Path $testDirectory "second-image.png"
    $bitmap = New-Object System.Drawing.Bitmap -ArgumentList 16, 12
    try {
        $bitmap.SetPixel(0, 0, [System.Drawing.Color]::CornflowerBlue)
        $bitmap.Save($imagePath, [System.Drawing.Imaging.ImageFormat]::Png)
    }
    finally {
        $bitmap.Dispose()
    }
    Copy-Item -LiteralPath $imagePath -Destination $secondImagePath
    $expectedImageHex = [BitConverter]::ToString([IO.File]::ReadAllBytes($imagePath)).Replace("-", "")

    $imagePaths = New-Object "System.Collections.Generic.List[string]"
    [void]$imagePaths.Add($imagePath)
    [void]$imagePaths.Add($secondImagePath)
    $imageArguments = [Array]::CreateInstance([object], 2)
    $imageArguments.SetValue($apartmentId, 0)
    $imageArguments.SetValue($imagePaths, 1)
    [void]$apartmentService.GetType().GetMethod("AddImagesToApartment").Invoke($apartmentService, $imageArguments)

    $backupPath = Join-Path $testDirectory "backup.db"
    $backupService = [Activator]::CreateInstance($application.GetType("emlakci.Services.DatabaseBackupService"))

    $apartmentList = $apartmentService.GetAll()
    $detailedApartment = $apartmentService.GetById($apartmentId)
    try {
        if ($apartmentList.Count -ne 1 -or $apartmentList[0].Images.Count -ne 1) {
            throw "Search results should load only one thumbnail image per listing."
        }

        if ($detailedApartment.Images.Count -ne 2) {
            throw "Opening a listing should load all of its images."
        }
    }
    finally {
        foreach ($image in $apartmentList[0].Images) {
            $image.Dispose()
        }
        foreach ($image in $detailedApartment.Images) {
            $image.Dispose()
        }
    }

    [void]$backupService.CreateBackup($backupPath)
    [void]$backupService.CreateBackup($backupPath)

    $apartmentType.GetProperty("Id").SetValue($apartment, 0, $null)
    $apartmentType.GetProperty("Title").SetValue($apartment, "Listing added after backup", $null)
    $addArguments.SetValue($apartment, 0)
    [void]$apartmentService.GetType().GetMethod("AddApartment").Invoke($apartmentService, $addArguments)

    [void]$backupService.RestoreBackup($backupPath)

    $connection = $databaseType.GetMethod("GetConnection").Invoke($null, [object[]]@())
    try {
        $command = $connection.CreateCommand()
        try {
            $command.CommandText = "SELECT (SELECT COUNT(*) FROM Apartments), (SELECT COUNT(*) FROM ApartmentImages), (SELECT COUNT(*) FROM ApartmentImages WHERE ApartmentId=@id), (SELECT COUNT(*) FROM ApartmentImages WHERE ApartmentId=@id AND ImageData IS NOT NULL), (SELECT hex(ImageData) FROM ApartmentImages WHERE ApartmentId=@id AND ImageData IS NOT NULL ORDER BY Id LIMIT 1)"
            [void]$command.Parameters.AddWithValue("@id", $apartmentId)
            $reader = $command.ExecuteReader()
            try {
                if (-not $reader.Read()) {
                    throw "Restored database returned no verification row."
                }

                if ($reader.GetInt32(0) -ne 1 -or $reader.GetInt32(1) -ne 3 -or
                    $reader.GetInt32(2) -ne 3 -or $reader.GetInt32(3) -ne 2 -or
                    $reader.GetString(4) -ne $expectedImageHex) {
                    throw "Restore did not preserve the backed-up listing and image data."
                }
            }
            finally {
                $reader.Dispose()
            }
        }
        finally {
            $command.Dispose()
        }
    }
    finally {
        $connection.Dispose()
    }

    $corruptBackupPath = Join-Path $testDirectory "invalid.db"
    [IO.File]::WriteAllText($corruptBackupPath, "not a SQLite database")
    $restoreRejected = $false
    try {
        $backupService.RestoreBackup($corruptBackupPath)
    }
    catch {
        $restoreRejected = $true
    }

    if (-not $restoreRejected) {
        throw "Restore unexpectedly accepted a non-database file."
    }

    $connection = $databaseType.GetMethod("GetConnection").Invoke($null, [object[]]@())
    try {
        $command = $connection.CreateCommand()
        try {
            $command.CommandText = "SELECT COUNT(*) FROM Apartments"
            if ([int]$command.ExecuteScalar() -ne 1) {
                throw "Rejecting an invalid backup changed the live database."
            }
        }
        finally {
            $command.Dispose()
        }
    }
    finally {
        $connection.Dispose()
    }

    $badPaths = New-Object "System.Collections.Generic.List[string]"
    [void]$badPaths.Add((Join-Path $testDirectory "missing-image.png"))
    $apartmentType.GetProperty("Id").SetValue($apartment, 0, $null)
    $apartmentType.GetProperty("Title").SetValue($apartment, "Failed insert test", $null)
    $addArguments.SetValue($badPaths, 1)
    $insertRejected = $false
    try {
        [void]$apartmentService.GetType().GetMethod("AddApartment").Invoke($apartmentService, $addArguments)
    }
    catch {
        if ($_.Exception.InnerException -isnot [IO.FileNotFoundException]) {
            throw
        }
        $insertRejected = $true
    }

    $connection = $databaseType.GetMethod("GetConnection").Invoke($null, [object[]]@())
    try {
        $command = $connection.CreateCommand()
        try {
            $command.CommandText = "SELECT COUNT(*) FROM Apartments"
            if (-not $insertRejected -or [int]$command.ExecuteScalar() -ne 1) {
                throw "A failed image insert left a partial apartment record."
            }
        }
        finally {
            $command.Dispose()
        }
    }
    finally {
        $connection.Dispose()
    }

    $editableApartment = $apartmentService.GetById($apartmentId)
    $apartmentType.GetProperty("Title").SetValue($editableApartment, "Failed update test", $null)
    $deleteIds = New-Object "System.Collections.Generic.List[int]"
    $connection = $databaseType.GetMethod("GetConnection").Invoke($null, [object[]]@())
    try {
        $command = $connection.CreateCommand()
        try {
            $command.CommandText = "SELECT Id FROM ApartmentImages WHERE ApartmentId=@id AND ImageData IS NOT NULL ORDER BY Id LIMIT 1"
            [void]$command.Parameters.AddWithValue("@id", $apartmentId)
            [void]$deleteIds.Add([int]$command.ExecuteScalar())
        }
        finally {
            $command.Dispose()
        }
    }
    finally {
        $connection.Dispose()
    }

    $updateArguments = [Array]::CreateInstance([object], 3)
    $updateArguments.SetValue($editableApartment, 0)
    $updateArguments.SetValue($badPaths, 1)
    $updateArguments.SetValue($deleteIds, 2)
    $updateRejected = $false
    try {
        [void]$apartmentService.GetType().GetMethod("UpdateApartment").Invoke($apartmentService, $updateArguments)
    }
    catch {
        if ($_.Exception.InnerException -isnot [IO.FileNotFoundException]) {
            throw
        }
        $updateRejected = $true
    }
    finally {
        foreach ($image in $editableApartment.Images) {
            $image.Dispose()
        }
    }

    $connection = $databaseType.GetMethod("GetConnection").Invoke($null, [object[]]@())
    try {
        $command = $connection.CreateCommand()
        try {
            $command.CommandText = "SELECT (SELECT Title FROM Apartments WHERE Id=@id), (SELECT COUNT(*) FROM ApartmentImages WHERE ApartmentId=@id)"
            [void]$command.Parameters.AddWithValue("@id", $apartmentId)
            $reader = $command.ExecuteReader()
            try {
                if (-not $reader.Read() -or -not $updateRejected -or
                    $reader.GetString(0) -ne "Backup test listing" -or $reader.GetInt32(1) -ne 3) {
                    throw "A failed image update did not roll back its data and image deletion."
                }
            }
            finally {
                $reader.Dispose()
            }
        }
        finally {
            $command.Dispose()
        }
    }
    finally {
        $connection.Dispose()
    }

    Write-Output "PASS: thumbnail loading, full-detail images, atomic image saves, backup/restore, image-byte preservation, and invalid-backup safety."
}
finally {
    if (Test-Path -LiteralPath $testDirectory) {
        Remove-Item -LiteralPath $testDirectory -Recurse -Force
    }
}
