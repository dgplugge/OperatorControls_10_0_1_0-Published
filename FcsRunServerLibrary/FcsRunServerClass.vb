Imports System.Management
Imports HelperClasses

Public Class FcsRunServerClass

    Private Shared mSharePath As ArrayList
    Private Shared mShareName As ArrayList

    Private Shared mServerExperimentRoots = Nothing
    Public Shared ReadOnly Property ServerExperimentsRoots As ArrayList
        Get
            If mServerExperimentRoots Is Nothing Then ScanExperimentRoots()
            Return mServerExperimentRoots
        End Get
    End Property

    Private Shared mServerFcsRunRoots = Nothing
    Public Shared ReadOnly Property ServerFcsRunRoots As ArrayList
        Get
            If mServerFcsRunRoots Is Nothing Then ScanExperimentRoots()
            Return mServerFcsRunRoots
        End Get
    End Property

    ' dgp rev 11/17/08 location on the server for user data
    Private Shared mCreateUser As Boolean
    Public Shared ReadOnly Property CreateUser(user As String) As Boolean
        Get
            Dim val = Utility.Create_Tree(System.IO.Path.Combine(ServerConfigLibrary.ServerPaths.ServerUsersRootPath, user))
            Return val
        End Get
    End Property

    ' dgp rev 2/13/07 Scan files based upon current user and current run
    Public Shared ReadOnly Property UserRunPath(ByVal user, ByVal run) As String
        Get
            For Each path In ServerFcsRunRoots
                If (System.IO.Directory.Exists(path)) Then
                    path = System.IO.Path.Combine(path, user)
                    If (System.IO.Directory.Exists(path)) Then
                        path = System.IO.Path.Combine(path, run)
                        If (System.IO.Directory.Exists(path)) Then Return path
                    End If
                End If
            Next
            Return Nothing
        End Get
    End Property

    Private Shared mUserRunSpace As Long
    Public Shared ReadOnly Property UserRunSpace() As Long
        Get
            Return mUserRunSpace
        End Get
    End Property

    Public Shared Sub ServerUserSpaceThread()

        Dim idx = 0
        mUserRunSpace = 0
        For Each path In ServerFcsRunRoots

            If (System.IO.Directory.Exists(path)) Then
                path = System.IO.Path.Combine(path, CurrentUser)
                If (System.IO.Directory.Exists(path)) Then
                    Try
                        mUserRunSpace = Utility.FolderSize(path, True) + mUserRunSpace
                    Catch ex As Exception

                    End Try
                End If
            End If

        Next

        RaiseEvent ServerUserEvent()

    End Sub

    Private Shared mSizeThread As Threading.Thread
    Public Shared Property SizeThread() As Threading.Thread
        Get
            Return mSizeThread
        End Get
        Set(ByVal value As Threading.Thread)
            mSizeThread = value
        End Set
    End Property

    Public Shared Event ServerUserEvent()

    Private Shared mCurrentUser As String
    Public Shared Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
        Set(ByVal value As String)
            mCurrentUser = value
        End Set
    End Property

    Public Shared Sub ServerUserSpaceLaunch(user As String)

        CurrentUser = user

        mSizeThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ServerUserSpaceThread))
        mSizeThread.Name = "FCS Downloader"

        ' dgp rev 10/19/09 Reinsert the event handler
        '        AddHandler objPVW.ExitedEvent, AddressOf ProcessDone

        mSizeThread.Start()

    End Sub

    ' dgp rev 2/13/07 Scan files based upon current user and current run
    Public Shared ReadOnly Property ServerUserRun(ByVal user, ByVal run) As ArrayList
        Get
            ServerUserRun = New ArrayList

            Dim path = ServerConfigLibrary.ServerPaths.ServerFcsRunPath
            If (System.IO.Directory.Exists(path)) Then
                path = System.IO.Path.Combine(path, user)
                If (System.IO.Directory.Exists(path)) Then
                    path = System.IO.Path.Combine(path, run)
                    If (System.IO.Directory.Exists(path)) Then
                        Dim fcs
                        For Each fcs In System.IO.Directory.GetFiles(path)
                            ServerUserRun.Add(System.IO.Path.GetFileName(fcs))
                        Next
                    End If
                End If
            End If
        End Get
    End Property


    Public Shared Function ServerClearUserRun(user As String, run As String) As Boolean

        ServerClearUserRun = False
        Dim path = System.IO.Path.Combine(ServerConfigLibrary.ServersList.PrimaryServer, "Upload")
        If (System.IO.Directory.Exists(path)) Then
            path = System.IO.Path.Combine(path, "FCSRun")
            If (System.IO.Directory.Exists(path)) Then
                path = System.IO.Path.Combine(path, user)
                Dim userpath = path
                If (System.IO.Directory.Exists(path)) Then
                    path = System.IO.Path.Combine(path, run)
                    If (System.IO.Directory.Exists(path)) Then
                        If System.IO.Path.GetFileName(path).ToLower.StartsWith("reserved") Then
                            Return True
                        Else
                            Dim arr = System.IO.Path.GetFileName(path).ToLower.Split("_")
                            If arr(arr.Length - 1).ToString.Substring(0, 1) = "r" Then
                                Dim runnum = 0
                                If Long.TryParse(arr(arr.Length - 1).ToString.Substring(1, 5), runnum) Then
                                    Dim reservename = (String.Format("Reserved_R{0:D5}", CInt(runnum)))
                                    Dim reservepath = System.IO.Path.Combine(userpath, reservename)
                                    If Not System.IO.Directory.Exists(reservepath) Then
                                        Try
                                            System.IO.Directory.Delete(path, True)
                                            System.IO.Directory.CreateDirectory(reservepath)
                                        Catch ex As Exception

                                        End Try
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
            End If
        End If

    End Function


    Public Shared Function ServerUserRuns(ByVal user) As ArrayList

        ServerUserRuns = New ArrayList

        Dim FcsRunRoots = FcsRunServerLibrary.FcsRunServerClass.ServerFcsRunRoots

        Dim idx = 0
        For Each root In FcsRunRoots

            Dim Path = System.IO.Path.Combine(root, user)
            If (System.IO.Directory.Exists(Path)) Then
                Dim run
                For Each run In System.IO.Directory.GetDirectories(Path)
                    Dim runname = System.IO.Path.GetFileNameWithoutExtension(run)
                    If Not ServerUserRuns.Contains(runname) Then ServerUserRuns.Add(System.IO.Path.GetFileNameWithoutExtension(run))
                Next
            End If

        Next

    End Function

    ' dgp rev 9/13/2010
    Public Shared Sub ScanExperimentRoots()

        mServerExperimentRoots = New ArrayList
        mServerFcsRunRoots = New ArrayList

        Dim query As ManagementObjectSearcher

        Dim queryCollection As ManagementObjectCollection

        Dim query_command As String = "SELECT * FROM Win32_Share"

        For Each server In ServerConfigLibrary.ServersList.ActiveServerList

            Dim msc As ManagementScope = New ManagementScope("\\" & server.ToString &
             "\root\cimv2")

            Dim select_query As SelectQuery = New SelectQuery(query_command)

            query = New ManagementObjectSearcher(msc, select_query)
            queryCollection = query.Get()

            Dim management_object As ManagementObject

            For Each management_object In queryCollection
                Dim name = management_object("Name").ToString
                Dim path = String.Format("\\{0}\{1}\FCSRun", server, name)
                If name.Length > 2 And System.IO.Directory.Exists(path) Then mServerFcsRunRoots.add(path)
                Dim path2 = String.Format("\\{0}\{1}\Experiments", server, name)
                If name.Length > 2 And System.IO.Directory.Exists(path2) Then mServerExperimentRoots.add(path)
            Next management_object

        Next

    End Sub

End Class
