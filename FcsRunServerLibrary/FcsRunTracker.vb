Public Class FcsRunTracker

    Private mCurrentUser As String
    Public ReadOnly Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
    End Property

    Public Sub New(user As String)

        mCurrentUser = user
        ScanUserRuns()

    End Sub

    Private mOldRunTracker As FCS_Classes.FCSRunTracking
    Public Property OldRunTracker() As FCS_Classes.FCSRunTracking
        Get
            Return mOldRunTracker
        End Get
        Set(ByVal value As FCS_Classes.FCSRunTracking)
            mOldRunTracker = value
        End Set
    End Property

    Private mobjImp As New HelperClasses.RunAs_Impersonator
    Public ReadOnly Property objImp() As HelperClasses.RunAs_Impersonator
        Get
            Return mobjImp
        End Get
    End Property

    Private mNewReserve As String
    Public Property NewReserve() As String
        Get
            Return mNewReserve
        End Get
        Set(ByVal value As String)
            mNewReserve = value
        End Set
    End Property

    Private mUserRunList = Nothing
    Public ReadOnly Property UserRunList() As FcsRunServerLibrary.UserRunList
        Get
            If mUserRunList Is Nothing Then mUserRunList = New FcsRunServerLibrary.UserRunList(CurrentUser)
            Return mUserRunList
        End Get
    End Property

    Private mCurrentMachine As String
    Public Property CurrentMachine() As String
        Get
            Return mCurrentMachine
        End Get
        Set(ByVal value As String)
            mCurrentMachine = value
        End Set
    End Property

    Public Sub CreateReserve()

        Dim path = FcsRunConfigModel.FcsRunConfig.CurrentServerFcsRunUpload
        path = System.IO.Path.Combine(path, CurrentUser.ToLower)
        Dim AlreadyExists = False

        If (HelperClasses.Utility.Create_Tree(path)) Then
            Dim item
            For Each item In System.IO.Directory.GetDirectories(path)
                If (System.IO.Path.GetFileNameWithoutExtension(item).Contains(NewReserve)) Then
                    AlreadyExists = True
                    Exit For
                End If
            Next

            If Not AlreadyExists Then
                path = System.IO.Path.Combine(path, "Reserved_" + NewReserve)
                If Not System.IO.Directory.Exists(path) Then
                    If HelperClasses.Utility.Create_Tree(path) Then
                        OldRunTracker = New FCS_Classes.FCSRunTracking(CurrentUser)
                        '                        OldRunTracker.Machine = CurrentMachine
                    End If
                End If
            End If
        End If

    End Sub

    Private mReserved = Nothing
    Public ReadOnly Property ReservedList() As ArrayList
        Get
            If mReserved Is Nothing Then ScanAllRuns()
            Return mReserved
        End Get
    End Property

    Private mReservedDatesHash As Hashtable

    Private mReservedDateList As ArrayList
    Public ReadOnly Property ReservedDateList() As ArrayList
        Get
            Return mReservedDateList
        End Get
    End Property

    Private mReservedRunFormattedNumbersList = Nothing
    Public ReadOnly Property ReservedRunFormattedNumbersList() As ArrayList
        Get
            If mReservedRunFormattedNumbersList Is Nothing Then ProcessReservedRuns()
            Return mReservedRunFormattedNumbersList
        End Get
    End Property

    Private mActiveRunFormattedNumbersList = Nothing
    Public ReadOnly Property ActiveRunFormattedNumbersList() As ArrayList
        Get
            If mActiveRunFormattedNumbersList Is Nothing Then ProcessActiveRuns()
            Return mActiveRunFormattedNumbersList
        End Get
    End Property

    Private mReservedRunPathList = Nothing
    Public ReadOnly Property ReservedRunPathList() As ArrayList
        Get
            If mReservedRunPathList Is Nothing Then ScanAllRuns()
            Return mReservedRunPathList
        End Get
    End Property

    Private mActiveRunPathList = Nothing
    Public ReadOnly Property ActiveRunPathList() As ArrayList
        Get
            If mActiveRunPathList Is Nothing Then ScanAllRuns()
            Return mActiveRunPathList
        End Get
    End Property

    Private Sub ProcessActiveRuns()

        mActiveRunFormattedNumbersList = New ArrayList
        For Each path In ActiveRunPathList
            Dim run = ExtractRunFromPath(path)
            If Not run = "" Then mActiveRunFormattedNumbersList.Add(run)
        Next
        mActiveRunFormattedNumbersList.sort()

    End Sub

    Private Sub ProcessReservedRuns()

        mReservedRunFormattedNumbersList = New ArrayList
        For Each path In ReservedRunPathList
            Dim run = ExtractRunFromPath(path)
            If Not run = "" Then mReservedRunFormattedNumbersList.Add(run)
        Next
        mReservedRunFormattedNumbersList.sort()

    End Sub

    Private Function ExtractRunFromPath(path As String) As String

        ExtractRunFromPath = ""
        Try
            Dim fullname = System.IO.Path.GetFileNameWithoutExtension(path)
            Dim info = fullname.ToString.Split("_")
            Dim run = info(info.Count - 1)
            run = info(info.Length - 1)
            If run.Length = 6 Then
                If (run.ToString.Substring(0, 1).ToUpper = "R") Then
                    ExtractRunFromPath = run
                End If
            End If
        Catch ex As Exception

        End Try

    End Function

    Private Sub ScanAllRuns()

        mActiveRunPathList = New ArrayList
        mReservedRunPathList = New ArrayList

        Dim item
        If (Not UserRunList.UserFullPathRunList.Count = 0) Then
            For Each item In UserRunList.UserFullPathRunList
                Try
                    If (item.ToUpper.Contains("RESERVED")) Then
                        mReservedRunPathList.Add(item)
                    Else
                        mActiveRunPathList.Add(item)
                    End If
                Catch ex As Exception

                End Try
            Next
        End If

    End Sub

    Private mLastRunNumber = Nothing
    Public ReadOnly Property LastRunNumber() As Integer
        Get
            If mLastRunNumber Is Nothing Then ScanAllRuns()
            Return mLastRunNumber
        End Get
    End Property

    Public Shared Function ConvertRun(ByVal run As Integer) As String

        ConvertRun = (String.Format("R{0:D5}", CInt(run)))

    End Function

    Public Shared Function ConvertRun(ByVal run As String) As Integer

        Try
            ConvertRun = CInt(run.ToUpper.Replace("R", ""))
        Catch ex As Exception
            Return 0
        End Try

    End Function



    Private Sub ScanUserRuns()

        OldRunTracker = Nothing
        OldRunTracker = New FCS_Classes.FCSRunTracking(CurrentUser, objImp)
        OldRunTracker.FullListOfRuns = UserRunList.UserFullPathRunList
        OldRunTracker.AriaRunRoot = FcsRunConfigModel.FcsRunConfig.CurrentServerFcsRunUpload

    End Sub

End Class
