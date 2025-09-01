Imports System.Management

Public Class ServerExperimentShare

    Public Shared Function LargestDisk() As String

        Dim ms As System.Management.ManagementScope
        Dim oq As System.Management.ObjectQuery
        Dim mos As System.Management.ManagementObjectSearcher
        Dim obj As System.Management.ManagementObject
        Dim ans As Double = 0.0
        Dim name As String

        Dim LargestSpace As Int64
        LargestDisk = ""

        Dim NameHash As New Hashtable
        Dim OrderHash As New Hashtable
        Dim SizeArray As New ArrayList

        ' The "scope" includes the name of the PC and the WMI namespace
        ms = New System.Management.ManagementScope("\\" & ServerConfigLibrary.ServersList.PrimaryServer & _
         "\root\cimv2")

        ' use WQL to get just the one instance we want.  This should look familiar
        ' to those who are used to SQL
        oq = New System.Management.ObjectQuery("select FreeSpace, Name, VolumeName from Win32_LogicalDisk where DriveType=3")
        ' execute the query
        mos = New System.Management.ManagementObjectSearcher(ms, oq)

        For Each obj In mos.Get
            ans = Convert.ToDouble(obj("FreeSpace")) / (1024.0# * 1024.0#)
            name = Convert.ToString(obj("Name"))
            If ans > LargestSpace Then
                LargestSpace = CInt(ans)
                LargestDisk = name
            End If
        Next

        Return LargestDisk

    End Function

    ' dgp rev 9/13/2010
    Private Shared Function ShareExists(ByVal name) As Boolean

        Dim query As ManagementObjectSearcher
        Dim queryCollection As ManagementObjectCollection

        Dim query_command As String = "SELECT * FROM Win32_Share"

        Dim msc As ManagementScope = New ManagementScope("\\" & ServerConfigLibrary.ServersList.PrimaryServer.ToString & _
         "\root\cimv2")

        Dim select_query As SelectQuery = New SelectQuery(query_command)

        query = New ManagementObjectSearcher(msc, select_query)
        queryCollection = query.Get()

        Dim management_object As ManagementObject

        For Each management_object In queryCollection
            If management_object("Name").ToString.ToLower = name.ToString.ToLower Then Return True
        Next management_object

        Return False

    End Function

    ' dgp rev 9/13/2010
    Public Shared Function CheckBackupShare(ByVal ShareName) As Boolean

        Try

            Dim query As ManagementObjectSearcher
            Dim queryCollection As ManagementObjectCollection

            Dim query_command As String = "SELECT * FROM Win32_Share"

            Dim msc As ManagementScope = New ManagementScope("\\" & ServerConfigLibrary.ServersList.PrimaryServer.ToString & _
             "\root\cimv2")

            Dim select_query As SelectQuery = New SelectQuery(query_command)

            query = New ManagementObjectSearcher(msc, select_query)
            queryCollection = query.Get()

            Dim management_object As ManagementObject

            For Each management_object In queryCollection
                If management_object("Name").ToString.ToLower = ShareName.ToString.ToLower Then Return True
            Next management_object

        Catch ex As Exception

        End Try

        Return False

    End Function

    ' dgp rev 9/13/2010
    Public Shared Function CheckShare(ByVal ShareName) As Boolean

        Dim query As ManagementObjectSearcher
        Dim queryCollection As ManagementObjectCollection

        Dim query_command As String = "SELECT * FROM Win32_Share"

        Dim msc As ManagementScope = New ManagementScope("\\" & ServerConfigLibrary.ServersList.PrimaryServer & _
         "\root\cimv2")

        Dim select_query As SelectQuery = New SelectQuery(query_command)

        query = New ManagementObjectSearcher(msc, select_query)
        queryCollection = query.Get()

        Dim management_object As ManagementObject

        For Each management_object In queryCollection
            If management_object("Name").ToString.ToLower = ShareName.ToString.ToLower Then Return True
        Next management_object

        Return False

    End Function

    Public Shared XMLSettings As New ServerDynamic("FlowObsoleteServer")
    ' dgp rev 11/17/08 Flow Root on the Flow Lab Server
    Private Shared mShareBackupExperRoot As String = ""
    Public Shared Property ShareBackupExperRoot() As String
        Get
            If (Not mShareBackupExperRoot = "") Then Return mShareBackupExperRoot
            If (XMLSettings.Exists("ShareBackupExper")) Then
                mShareBackupExperRoot = XMLSettings.GetSetting("ShareBackupExper")
            Else
                mShareBackupExperRoot = "Experiments"
            End If
            Return mShareBackupExperRoot
        End Get
        Set(ByVal value As String)
            mShareBackupExperRoot = value
        End Set
    End Property

    Private Shared mCIMV2 As String
    Private Shared mScope As ManagementScope
    Private Shared mPath As String
    Private Shared mClass As Management.ManagementClass

    Public Shared Function CreateRemoteFolder(ByVal path) As Boolean

        CreateRemoteFolder = False
        Dim mPath As String = path
        Try
            ' assemble the string so the scope represents the remote server
            mPath = String.Format("\\{0}\root\cimv2", ServerConfigLibrary.ServersList.PrimaryServer)

            ' connect to WMI on the remote server
            mScope = New ManagementScope(mPath)

            ' create a new instance of the Win32_Share WMI object
            mClass = New ManagementClass("Win32_Process")

            ' set the scope of the new instance to that created above
            mClass.Scope = mScope

            ' Get an input parameters object for this method
            Dim inParams As ManagementBaseObject = mClass.GetMethodParameters("Create")

            ' Fill in input parameter values
            inParams("CommandLine") = String.Format("cmd.exe /c md {0}", path)

            ' Execute the method
            Dim outParams As ManagementBaseObject = mClass.InvokeMethod("Create", inParams, Nothing)


            If CInt(outParams("returnValue")) = 0 Then
                CreateRemoteFolder = True
            End If

        Catch ex As Exception

        End Try

    End Function

End Class
