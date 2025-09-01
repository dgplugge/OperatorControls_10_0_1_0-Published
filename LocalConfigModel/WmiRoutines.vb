Public Class WmiRoutines

    Public Shared Sub GetLogical()

        Dim ComputerName = "."
        Dim wmiServices = GetObject(
    "winmgmts:{impersonationLevel=Impersonate}!//" _
    & ComputerName)
        ' Get physical disk drive
        Dim wmiLogicalDrives = wmiServices.ExecQuery("SELECT DeviceID, VolumeSerialNumber  FROM Win32_LogicalDisk")
        For Each Log In wmiLogicalDrives
            Dim info3 = Log.VolumeSerialNumber

            Dim LogicalDisks = wmiServices.ExecQuery _
            ("ASSOCIATORS OF {Win32_LogicalDrive.DeviceID='" _
             & Log.DeviceID & "'} WHERE AssocClass = Win32_LogicalDiskToPartition")
            For Each lg In LogicalDisks
                Dim info = lg
                Dim info2 = lg
            Next
        Next

    End Sub

    Public Shared Sub GetInterface()

        Dim ComputerName = "."
        Dim wmiServices = GetObject(
    "winmgmts:{impersonationLevel=Impersonate}!//" _
    & ComputerName)
        ' Get physical disk drive
        Dim wmiDiskDrives = wmiServices.ExecQuery(
    "SELECT Caption, DeviceID FROM Win32_DiskDrive")

        For Each wmiDiskDrive In wmiDiskDrives
            Console.WriteLine("Disk drive Caption: " & wmiDiskDrive.Caption _
        & vbNewLine & "DeviceID: " _
        & " (" & wmiDiskDrive.DeviceID & ")")

            'Use the disk drive device id to
            ' find associated partition
            Dim query = "ASSOCIATORS OF {Win32_DiskDrive.DeviceID='" _
        & wmiDiskDrive.DeviceID & "'} WHERE AssocClass = Win32_DiskDriveToDiskPartition"
            Dim wmiDiskPartitions = wmiServices.ExecQuery(query)

            For Each wmiDiskPartition In wmiDiskPartitions
                'Use partition device id to find logical disk
                Dim wmiLogicalDisks = wmiServices.ExecQuery _
            ("ASSOCIATORS OF {Win32_DiskPartition.DeviceID='" _
             & wmiDiskPartition.DeviceID & "'} WHERE AssocClass = Win32_LogicalDiskToPartition")

                For Each wmiLogicalDisk In wmiLogicalDisks
                    Console.WriteLine("Drive letter associated" _
                & " with disk drive = " _
                & wmiDiskDrive.Caption _
                & wmiDiskDrive.DeviceID _
                & vbNewLine & " Partition = " _
                & wmiDiskPartition.DeviceID _
                & vbNewLine & " is " _
                & wmiLogicalDisk.VolumeSerialNumber)

                Next

                Dim LogicalDisks = wmiServices.ExecQuery _
            ("ASSOCIATORS OF {Win32_DiskPartition.DeviceID='" _
             & wmiDiskPartition.DeviceID & "'} WHERE ResultCLass=Win32_LogicalDisk")

                Dim sn = ""
                For Each ld In LogicalDisks
                    sn = ld.VolumeSerialNumber
                Next
                Dim info = sn
            Next
        Next

        '        Dim wql = "associators of {Win32_DiskPartition.DeviceID='Disk #1, Partition #1'} WHERE ResultCLass=Win32_LogicalDisk"

    End Sub

    Public Function GetRelated(ByVal relatedClass As String, ByVal relationshipClass As String, ByVal relationshipQualifier As String, ByVal relatedQualifier As String, ByVal relatedRole As String, ByVal thisRole As String, ByVal classDefinitionsOnly As Boolean, ByVal options As System.Management.EnumerationOptions) As System.Management.ManagementObjectCollection

        Return GetRelated

    End Function

End Class
