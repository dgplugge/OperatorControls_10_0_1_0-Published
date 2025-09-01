Imports System.IO
Imports System.Management
Imports DVDModel

Public Class LocalDrives

    Private Shared mDVDDrive As String
    Public Shared ReadOnly Property DVDDrive() As String
        Get
            If mDVDDriveExists Is Nothing Then ScanDrives()
            Return mDVDDrive
        End Get
    End Property

    Private Shared mDVDDriveExists = Nothing
    Public Shared ReadOnly Property DVDDriveExists() As Boolean
        Get
            If mDVDDriveExists Is Nothing Then ScanDrives()
            Return mDVDDriveExists
        End Get
    End Property

    Private Shared mDVDInfo As DriveInfo
    Public Shared ReadOnly Property DVDInfo() As DriveInfo
        Get
            If mDVDDriveExists Is Nothing Then ScanDrives()
            Return mDVDInfo
        End Get
    End Property

    Public Shared ReadOnly Property DVDReady() As Boolean
        Get
            Return DVDInfo.IsReady
        End Get
    End Property

    Private Shared mRemovableDrive As String
    Public Shared ReadOnly Property RemovableDrive() As String
        Get
            If mRemovableDriveExists Is Nothing Then ScanDrives()
            Return mRemovableDrive
        End Get
    End Property

    Private Shared mRemovableDriveExists = Nothing
    Public Shared ReadOnly Property RemovableDriveExists() As Boolean
        Get
            If mRemovableDriveExists Is Nothing Then ScanDrives()
            Return mRemovableDriveExists
        End Get
    End Property

    Private Shared mRemovableInfo As DriveInfo
    Public Shared ReadOnly Property RemovableInfo() As DriveInfo
        Get
            If mRemovableDriveExists Is Nothing Then ScanDrives()
            Return mRemovableInfo
        End Get
    End Property

    Private Shared mCurrentBackupInfo = Nothing
    Public Shared ReadOnly Property CurrentRemovableInfo() As DriveInfo
        Get
            If mCurrentBackupInfo Is Nothing Then GetCurrentDefault()
            Return mCurrentBackupInfo
        End Get
    End Property

    Public Shared Sub GetVolume()

        AllDriveInfo()

        Try
            Dim uDrive = CurrentRemovableInfo.RootDirectory.Name.ToString.Substring(0, 2)
            Dim disk As System.Management.ManagementObject = New System.Management.ManagementObject("win32_logicaldisk.deviceid=""" + uDrive + ":""")
            disk.Get()
            mCurrentSerialNumber = disk("VolumeSerialNumber").ToString()
        Catch ex As Exception
            mCurrentSerialNumber = "N/A"
        End Try

    End Sub

    Private Shared mCurrentSerialNumber = Nothing
    Public Shared ReadOnly Property CurrentSerialNumber() As String
        Get
            If mCurrentSerialNumber Is Nothing Then GetVolume()
            Return mCurrentSerialNumber
        End Get
    End Property

    Public Shared ReadOnly Property RemovableReady() As Boolean
        Get
            Return RemovableInfo.IsReady
        End Get
    End Property

    Private Shared Sub GetCurrentDefault()

        If LocalConfigDatabase.LocalConfig.KeyExists("BackupDevice") Then
            mCurrentBackupDevice = LocalConfigDatabase.LocalConfig.GetValue("BackupDevice")
        Else
            If DVDDriveExists Then
                mCurrentBackupDevice = DVDDrive
            Else
                mCurrentBackupDevice = "D:\"
            End If
        End If
        LocalConfigDatabase.LocalConfig.SetKey("BackupDevice", mCurrentBackupDevice)
        mCurrentBackupInfo = New DriveInfo(mCurrentBackupDevice)

    End Sub

    Private Shared mCurrentBackupDevice = Nothing
    Public Shared Property CurrentRemovableDevice As String
        Get
            If mCurrentBackupDevice Is Nothing Then GetCurrentDefault()
            Return mCurrentBackupDevice
        End Get
        Set(ByVal value As String)
            mCurrentBackupDevice = value
            LocalConfigDatabase.LocalConfig.SetKey("BackupDevice", value)
            mCurrentBackupInfo = New DriveInfo(mCurrentBackupDevice)
        End Set
    End Property

    Public Shared Sub TestSetup()

        If Not mDVDDriveExists Then
            mDVDDrive = "D:\DVD Drive"
            mDVDDriveExists = True
            mDVDInfo = New DriveInfo("D:\")
        End If

        If Not mRemovableDriveExists Then
            mRemovableDrive = "D:\Removable Drive"
            mRemovableDriveExists = True
            mRemovableInfo = New DriveInfo("D:\")
        End If

    End Sub

    Private Shared mRemovableMediaList = Nothing
    Public Shared ReadOnly Property RemovableMediaList() As List(Of DriveInfo)
        Get
            If mRemovableMediaList Is Nothing Then ScanDrives()
            Return mRemovableMediaList
        End Get
    End Property

    Private Shared mAllDrives = Nothing
    Public Shared ReadOnly Property AllDrives() As List(Of DriveInfoClass)
        Get
            If mAllDrives Is Nothing Then AllDriveInfo()
            Return mAllDrives
        End Get
    End Property

    Private Shared Sub AllRemovableDrivesInfo()

        mAllRemovableDrives = New List(Of DriveInfoClass)
        For Each item In AllDrives
            If (item.MediaType.ToLower.Contains("external")) Or
                item.CurrentDriveInfo.DriveType = DriveType.CDRom Or
                item.CurrentDriveInfo.DriveType = DriveType.Removable Then mAllRemovableDrives.add(item)
        Next

    End Sub

    Private Shared mAllRemovableDrives = Nothing
    Public Shared ReadOnly Property AllRemovableDrives() As List(Of DriveInfoClass)
        Get
            If mAllRemovableDrives Is Nothing Then AllRemovableDrivesInfo()
            Return mAllRemovableDrives
        End Get
    End Property

    Private Shared Sub AllFixedDrivesInfo()

        mAllFixedDrives = New List(Of DriveInfoClass)
        For Each item In AllDrives
            If item.CurrentDriveInfo.DriveType = DriveType.Fixed Then mAllFixedDrives.add(item)
        Next

    End Sub

    Private Shared mAllFixedDrives = Nothing
    Public Shared ReadOnly Property AllFixedDrives() As List(Of DriveInfoClass)
        Get
            If mAllFixedDrives Is Nothing Then AllFixedDrivesInfo()
            Return mAllFixedDrives
        End Get
    End Property

    Private Shared mCurrentModel As String
    Public Shared Property CurrentModel() As String
        Get
            Return mCurrentModel
        End Get
        Set(ByVal value As String)
            mCurrentModel = value
        End Set
    End Property

    Private Shared mCurrentMediaType As String
    Public Shared Property CurrentMediaType() As String
        Get
            Return mCurrentMediaType
        End Get
        Set(ByVal value As String)
            mCurrentMediaType = value
        End Set
    End Property

    Private Shared mCurrentInterfaceType As String
    Public Shared Property CurrentInterfaceType() As String
        Get
            Return mCurrentInterfaceType
        End Get
        Set(ByVal value As String)
            mCurrentInterfaceType = value
        End Set
    End Property

    Public Class DriveVolInfo

        Private mDriveLetter As String
        Public Property DriveLetter() As String
            Get
                Return mDriveLetter
            End Get
            Set(ByVal value As String)
                mDriveLetter = value
            End Set
        End Property

        Private mMediaType As String
        Public Property MediaType() As String
            Get
                Return mMediaType
            End Get
            Set(ByVal value As String)
                mMediaType = value
            End Set
        End Property

        Private mInterfaceType As String
        Public Property InterfaceType() As String
            Get
                Return mInterfaceType
            End Get
            Set(ByVal value As String)
                mInterfaceType = value
            End Set
        End Property

        Private mModel As String
        Public Property Model() As String
            Get
                Return mModel
            End Get
            Set(ByVal value As String)
                mModel = value
            End Set
        End Property

    End Class

    Private Shared mDriveVolInfoList As List(Of DriveVolInfo)
    Public Shared Property DriveVolInfoList() As List(Of DriveVolInfo)
        Get
            Return mDriveVolInfoList
        End Get
        Set(ByVal value As List(Of DriveVolInfo))
            mDriveVolInfoList = value
        End Set
    End Property

    Public Shared Sub ScanDriveVolInfo()

        DriveVolInfoList = New List(Of DriveVolInfo)

        For Each drive As ManagementObject In New ManagementObjectSearcher("select DeviceID, MediaType,InterfaceType,Model from Win32_DiskDrive").[Get]()
            Dim partitionCollection As ManagementObjectCollection = New ManagementObjectSearcher(String.Format("associators of {{Win32_DiskDrive.DeviceID='{0}'}} " & "where AssocClass = Win32_DiskDriveToDiskPartition", drive("DeviceID"))).[Get]()

            For Each partition As ManagementObject In partitionCollection

                If partition IsNot Nothing Then
                    Dim logicalCollection As ManagementObjectCollection = New ManagementObjectSearcher(String.Format("associators of {{Win32_DiskPartition.DeviceID='{0}'}} " & "where AssocClass= Win32_LogicalDiskToPartition", partition("DeviceID"))).[Get]()

                    For Each logical As ManagementObject In logicalCollection

                        If logical IsNot Nothing Then
                            Dim volumeEnumerator As ManagementObjectCollection.ManagementObjectEnumerator = New ManagementObjectSearcher(String.Format("select DeviceID from Win32_LogicalDisk " & "where Name='{0}'", logical("Name"))).[Get]().GetEnumerator()
                            volumeEnumerator.MoveNext()
                            Dim volume As ManagementObject = CType(volumeEnumerator.Current, ManagementObject)

                            Try
                                Dim DriveVolInfo = New DriveVolInfo
                                DriveVolInfo.DriveLetter = volume("DeviceID")
                                DriveVolInfo.MediaType = drive("MediaType").ToString()
                                DriveVolInfo.InterfaceType = drive("InterfaceType").ToString()
                                DriveVolInfo.Model = drive("Model").ToString()
                                DriveVolInfoList.Add(DriveVolInfo)
                            Catch ex As Exception

                            End Try

                        End If
                    Next
                End If
            Next
        Next


    End Sub

    Public Shared Function IsProjectOnExternalDisk(ByVal driveLetter As String) As Boolean
        Dim retVal As Boolean = False
        driveLetter = driveLetter.TrimEnd("\"c)

        DriveVolInfoList = New List(Of DriveVolInfo)

        For Each drive As ManagementObject In New ManagementObjectSearcher("select DeviceID, MediaType,InterfaceType from Win32_DiskDrive").[Get]()
            Dim partitionCollection As ManagementObjectCollection = New ManagementObjectSearcher(String.Format("associators of {{Win32_DiskDrive.DeviceID='{0}'}} " & "where AssocClass = Win32_DiskDriveToDiskPartition", drive("DeviceID"))).[Get]()

            For Each partition As ManagementObject In partitionCollection

                If partition IsNot Nothing Then
                    Dim logicalCollection As ManagementObjectCollection = New ManagementObjectSearcher(String.Format("associators of {{Win32_DiskPartition.DeviceID='{0}'}} " & "where AssocClass= Win32_LogicalDiskToPartition", partition("DeviceID"))).[Get]()

                    For Each logical As ManagementObject In logicalCollection

                        If logical IsNot Nothing Then
                            Dim volumeEnumerator As ManagementObjectCollection.ManagementObjectEnumerator = New ManagementObjectSearcher(String.Format("select DeviceID from Win32_LogicalDisk " & "where Name='{0}'", logical("Name"))).[Get]().GetEnumerator()
                            volumeEnumerator.MoveNext()
                            Dim volume As ManagementObject = CType(volumeEnumerator.Current, ManagementObject)

                            CurrentMediaType = drive("MediaType").ToString()
                            CurrentInterfaceType = drive("InterfaceType").ToString()
                            Dim info = volume("DeviceID")

                            Dim DriveVolInfo = New DriveVolInfo
                            DriveVolInfo.DriveLetter = info
                            DriveVolInfo.MediaType = CurrentMediaType
                            DriveVolInfo.InterfaceType = CurrentInterfaceType
                            DriveVolInfoList.Add(DriveVolInfo)

                            If driveLetter.ToLowerInvariant().Equals(volume("DeviceID").ToString().ToLowerInvariant()) AndAlso (drive("MediaType").ToString().ToLowerInvariant().Contains("external") OrElse drive("InterfaceType").ToString().ToLowerInvariant().Contains("usb")) Then
                                retVal = True
                                Exit For
                            End If
                        End If
                    Next
                End If
            Next
        Next

        Return retVal
    End Function

    Private Shared Sub ScanCDROMDrives()

        Dim searcher As ManagementObjectSearcher = New ManagementObjectSearcher("Select Name, Drive, MediaLoaded, MediaType, SerialNumber, VolumeSerialNumber from Win32_CDROMDrive")
        For Each cdrom As ManagementObject In searcher.Get()
            For Each item In cdrom.Properties
                Dim info = item
            Next
        Next

    End Sub

    Public Shared Sub getSection2(ByVal scope As ManagementScope)
        Dim query As ObjectQuery = New ObjectQuery("SELECT * FROM Win32_LogicalDisk")
        Dim searcher As ManagementObjectSearcher = New ManagementObjectSearcher(scope, query)
        Dim queryCollection As ManagementObjectCollection = searcher.[Get]()

        For Each m As ManagementObject In queryCollection
            '            Console.WriteLine(Math.Round((Convert.ToDecimal(m("Size")) / 1073741824), 2))

            Dim info5 = m("Name")
            For Each b As ManagementObject In m.GetRelated("Win32_DiskPartition")

                Dim info6 = b("Name")
                For Each c As ManagementBaseObject In b.GetRelated("Win32_DiskDrive")

                    Dim info = c("Model")
                    '                    Dim info2 = b
                    Dim info3 = m("MediaType")
                    Dim info4 = m

                    'If Convert.ToInt32(c("DriveType")) = 3 Then
                    '    Console.WriteLine(vbTab & " System: {0}", m("SystemName"))
                    '    Console.WriteLine(vbTab & " Size: {0}", Math.Round((Convert.ToDecimal(m("Size")) / 1073741824), 2))
                    '    Console.WriteLine(vbTab & " Health: {0}", Convert.ToString(m("Status")))
                    'End If
                Next
            Next
        Next
    End Sub

    Private Shared Sub AllDriveInfo()

        mAllDrives = New List(Of DriveInfoClass)

        Try
            Dim query As ManagementObjectSearcher
            Dim queryCollection As ManagementObjectCollection

            Dim query_command As String = "select * from Win32_LogicalDisk"

            Dim msc As ManagementScope = New ManagementScope("\\.\root\cimv2")

            getSection2(msc)

            Dim select_query As SelectQuery = New SelectQuery(query_command)

            query = New ManagementObjectSearcher(msc, select_query)
            queryCollection = query.Get()

            Dim management_object As ManagementObject

            ScanDriveVolInfo()

            ScanCDROMDrives

            For Each management_object In queryCollection
                Try
                    Dim DevIdent = ""
                    Dim SN = ""
                    Dim Valid = True
                    For Each item In management_object.Properties
                        If item.Name = "DeviceID" Then
                            DevIdent = item.Value
                            Dim info = (From row In DriveVolInfoList Where row.DriveLetter = item.Value).First
                            CurrentInterfaceType = info.InterfaceType
                            CurrentMediaType = info.MediaType
                            CurrentModel = info.Model
                        End If
                        If item.Name = "VolumeSerialNumber" Then
                            SN = ""
                            If item.Value IsNot Nothing Then SN = item.Value
                        End If
                        If item.Value IsNot Nothing Then
                            If item.Value.ToString.ToLower.Contains("network") Then
                                Valid = False
                            End If
                        End If
                    Next
                    If Valid Then mAllDrives.add(New DriveInfoClass(DevIdent, SN, CurrentMediaType, CurrentInterfaceType, CurrentModel))
                Catch ex As Exception

                End Try

            Next management_object

        Catch ex As Exception

        End Try


    End Sub

    Private Shared Sub ScanDrives()

        ' dgp rev 2/19/08 scan drives for valid locations
        Dim tmpinfo As DriveInfo

        mDVDDrive = "N/A"
        mDVDDriveExists = False
        mRemovableDrive = "N/A"
        mRemovableDriveExists = False
        mRemovableMediaList = New List(Of DriveInfo)
        For Each tmpinfo In DriveInfo.GetDrives
            Try
                If (tmpinfo.DriveType = DriveType.CDRom) Then
                    mDVDDrive = tmpinfo.Name
                    mDVDDriveExists = True
                    mDVDInfo = tmpinfo
                    mRemovableMediaList.Add(tmpinfo)
                End If
                If (tmpinfo.DriveType = DriveType.Removable) Then
                    mRemovableDrive = tmpinfo.Name
                    mRemovableDriveExists = True
                    mRemovableInfo = tmpinfo
                    mRemovableMediaList.Add(tmpinfo)
                End If
            Catch ex As Exception

            End Try
        Next
        '        If Environment.UserName.ToLower.Contains("plugged") Then TestSetup()

    End Sub

End Class
