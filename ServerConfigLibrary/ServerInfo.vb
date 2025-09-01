Imports System.Management

Public Class ServerInfo

    Private mServer As String
    Public ReadOnly Property Server() As String
        Get
            Return mServer
        End Get
    End Property

    Private mLocalDeviceList As ArrayList
    Public ReadOnly Property LocalDeviceList() As ArrayList
        Get
            Return mLocalDeviceList
        End Get
    End Property

    Private mShareNames = Nothing
    Public ReadOnly Property ShareNames() As ArrayList
        Get
            If mShareNames Is Nothing Then GetSharePaths()
            Return mShareNames
        End Get
    End Property

    Private mSharePaths = Nothing
    Public ReadOnly Property SharePaths() As Hashtable
        Get
            If mSharePaths Is Nothing Then GetSharePaths()
            Return mSharePaths
        End Get
    End Property

    Private mUniqueShareDeviceList = Nothing
    Public ReadOnly Property UniqueShareDeviceList() As ArrayList
        Get
            If mUniqueShareDeviceList Is Nothing Then GetSharePaths()
            Return mUniqueShareDeviceList
        End Get
    End Property


    ' dgp rev 9/13/2010
    Private Sub GetSharePaths()

        mShareNames = New ArrayList
        mSharePaths = New Hashtable
        mUniqueShareDeviceList = New ArrayList

        Dim query As ManagementObjectSearcher
        Dim queryCollection As ManagementObjectCollection

        Dim query_command As String = "SELECT * FROM Win32_Share"

        Dim msc As ManagementScope = New ManagementScope("\\" & Server.ToString & _
         "\root\cimv2")

        Dim select_query As SelectQuery = New SelectQuery(query_command)

        query = New ManagementObjectSearcher(msc, select_query)

        Try
            queryCollection = query.Get()

        Catch ex As Exception

        End Try

        Dim management_object As ManagementObject
        Dim name
        Dim path
        Dim dev
        mShareDeviceInfo = New Hashtable
        For Each management_object In queryCollection
            Try
                name = management_object("Name")
                If Not name.ToString.EndsWith("$") Then
                    mShareNames.Add(name)
                    path = management_object("Path")
                    mSharePaths.Add(name, path)
                    dev = System.IO.Path.GetPathRoot(path).Substring(0, 2)
                    If Not mUniqueShareDeviceList.Contains(dev) Then mUniqueShareDeviceList.Add(dev)
                    mShareDeviceInfo.Add(name, DeviceList(dev))
                End If
            Catch ex As Exception

            End Try
        Next management_object

    End Sub

    Private mShareDeviceInfo = Nothing
    Public ReadOnly Property ShareDeviceInfo() As Hashtable
        Get
            If mShareDeviceInfo Is Nothing Then GetSharePaths()
            Return mShareDeviceInfo
        End Get
    End Property

    Private mDeviceList = Nothing
    Public ReadOnly Property DeviceList As Hashtable
        Get
            If mDeviceList Is Nothing Then CalcDiskSpace()
            Return mDeviceList
        End Get
    End Property

    Structure DeviceParameters
        Public DeviceId As String
        Public FreeSpace As Long
        Public TotalSpace As Long
        Public FreeRatio As Long
    End Structure


    Public Sub CalcDiskSpace()

        Dim query As ManagementObjectSearcher
        Dim queryCollection As ManagementObjectCollection

        Dim query_command As String = "select * from Win32_LogicalDisk where DriveType=3"

        Dim msc As ManagementScope = New ManagementScope("\\" & Server & _
         "\root\cimv2")

        Dim select_query As SelectQuery = New SelectQuery(query_command)

        query = New ManagementObjectSearcher(msc, select_query)
        queryCollection = query.Get()

        Dim management_object As ManagementObject

        mDeviceList = New Hashtable
        ' Create a list of Packages to put into a Lookup data structure. 
        Dim DeviceParameterList As New System.Collections.Generic.List(Of DeviceParameters)

        For Each management_object In queryCollection
            Dim mFreeSpace = management_object("FreeSpace")
            Dim mTotalSpace = management_object("Size")
            Dim mFreeRatio = mFreeSpace / mTotalSpace
            Dim mDeviceId = management_object("DeviceId")
            Dim mValid = True
            DeviceParameterList.Add(New DeviceParameters With {.DeviceId = mDeviceId, .FreeSpace = mFreeSpace, .TotalSpace = mTotalSpace, .FreeRatio = mFreeRatio})
            mDeviceList.Add(mDeviceId, New DeviceParameters With {.DeviceId = mDeviceId, .FreeSpace = mFreeSpace, .TotalSpace = mTotalSpace, .FreeRatio = mFreeRatio})
        Next management_object

    End Sub



    Public Sub New(server As String)

        mServer = server

    End Sub

End Class
