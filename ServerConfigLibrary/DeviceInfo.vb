Imports System.Management

Public Class DeviceInfo

    Private mServer As String
    Public ReadOnly Property Server() As String
        Get
            Return mServer
        End Get
    End Property

    Private mTotalSpace = Nothing
    Public ReadOnly Property TotalSpace() As Long
        Get
            If mTotalSpace Is Nothing Then CalcDiskSpace()
            Return mTotalSpace
        End Get
    End Property

    Private mFreeRatio = Nothing
    Public ReadOnly Property FreeRatio() As Double
        Get
            If mFreeRatio Is Nothing Then CalcDiskSpace()
            Return mFreeRatio
        End Get
    End Property

    Private mDeviceId = Nothing
    Public ReadOnly Property DeviceId() As Double
        Get
            If mDeviceId Is Nothing Then CalcDiskSpace()
            Return mDeviceId
        End Get
    End Property

    Private mFreeSpace = Nothing
    Public ReadOnly Property FreeSpace() As Long
        Get
            If mFreeSpace Is Nothing Then CalcDiskSpace()
            Return mFreeSpace
        End Get
    End Property

    Private mValid = Nothing
    Public ReadOnly Property Valid() As Boolean
        Get
            If mValid Is Nothing Then CalcDiskSpace()
            Return mValid
        End Get
    End Property

    Public Sub New(server As String)

        mServer = server

    End Sub

    Private mDeviceList As Hashtable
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
            mFreeSpace = management_object("FreeSpace")
            mTotalSpace = management_object("Size")
            mFreeRatio = mFreeSpace / mTotalSpace
            mDeviceId = management_object("DeviceId")
            mValid = True
            DeviceParameterList.Add(New DeviceParameters With {.DeviceId = mDeviceId, .FreeSpace = mFreeSpace, .TotalSpace = mTotalSpace, .FreeRatio = mFreeRatio})
        Next management_object

    End Sub

End Class
