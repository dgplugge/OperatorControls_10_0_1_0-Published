Imports System.IO
Imports System.Management

Public Class DriveInfoLocal

    Public Shared Sub GetUSB()

        Dim ComputerName = "."
        Dim wmiServices = GetObject(
     "winmgmts:{impersonationLevel=Impersonate}!//" _
        & ComputerName)
        ' Get physical disk drive
        Dim wmiDiskDrives = wmiServices.ExecQuery(
 "SELECT Caption, DeviceID, InterfaceType FROM Win32_DiskDrive")

        For Each wmiDiskDrive In wmiDiskDrives
            Try
                Dim query = "ASSOCIATORS OF {Win32_DiskDrive.DeviceID='" _
              & wmiDiskDrive.DeviceID & "'} WHERE AssocClass = Win32_DiskDriveToDiskPartition"
                Dim wmiDiskPartitions = wmiServices.ExecQuery(query)

                For Each wmiDiskPartition In wmiDiskPartitions
                    Try
                        'Use partition device id to find logical disk
                        Dim wmiLogicalDisks = wmiServices.ExecQuery _
            ("ASSOCIATORS OF {Win32_DiskPartition.DeviceID='" _
             & wmiDiskPartition.DeviceID & "'} WHERE AssocClass = Win32_LogicalDiskToPartition")

                        For Each wmiLogicalDisk In wmiLogicalDisks

                            Try
                                If wmiDiskDrive.InterfaceType = "USB" Then

                                    mDriveInfoList.Add(New DriveInfoClass(wmiLogicalDisk.DeviceID))

                                End If

                            Catch ex As Exception

                            End Try

                        Next
                    Catch ex As Exception

                    End Try
                Next
            Catch ex As Exception

            End Try
        Next

    End Sub

    Public Class DriveInfoClass

        Private mDriveLetter As String
        Public ReadOnly Property DriveLetter() As String
            Get
                Return mDriveLetter
            End Get
        End Property

        Private mDriveSerialNumber As String
        Public ReadOnly Property DriveSerialNumber() As String
            Get
                Return mDriveSerialNumber
            End Get
        End Property


        Private mDriveInfo As DriveInfo
        Public ReadOnly Property DriveInfo() As DriveInfo
            Get
                Return mDriveInfo
            End Get
        End Property

        Public Function DriveSN(ByVal DriveLetter As String) As String

            DriveSN = ""
            Try
                Dim ld As ManagementObject = New ManagementObject(String.Format("Win32_Logicaldisk='{0}'", DriveLetter.Substring(0, 2)))
                If ld.Properties("VolumeSerialnumber") IsNot Nothing Then
                    If ld.Properties("VolumeSerialnumber").Value IsNot Nothing Then
                        Dim SerialNumber As String = ld.Properties("VolumeSerialnumber").Value.ToString()
                        DriveSN = SerialNumber
                    End If
                End If
            Catch ex As Exception
            End Try

        End Function

        Public Sub RecalcSN()

            mDriveSerialNumber = DriveSN(DriveLetter)

        End Sub

        Public Sub New(drv As String)

            mDriveInfo = New DriveInfo(drv)
            mDriveLetter = mDriveInfo.Name
            mDriveSerialNumber = DriveSN(drv)

        End Sub

    End Class

    Public Shared Sub RescanSerialNumbers()

        For Each item In DriveInfoList
            item.RecalcSN()
        Next

    End Sub

    Public Shared Sub RescanLocal()

        mDriveInfoList = New List(Of DriveInfoClass)
        GetCDRom()
        GetUSB()

    End Sub

    Private Shared mDriveInfoList = Nothing
    Public Shared ReadOnly Property DriveInfoList() As List(Of DriveInfoClass)
        Get
            If mDriveInfoList Is Nothing Then
                mDriveInfoList = New List(Of DriveInfoClass)
                GetCDRom()
                GetUSB()
            End If
            Return mDriveInfoList
        End Get
    End Property

    Private Shared Sub GetCDRom()

        For Each item In System.IO.Directory.GetLogicalDrives

            Dim info As DriveInfo = New System.IO.DriveInfo(item)
            If Not info.DriveType = IO.DriveType.Network Then
                mDriveInfoList.Add(New DriveInfoClass(info.Name))
            End If

        Next

    End Sub

End Class
