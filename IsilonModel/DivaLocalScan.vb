Public Class DivaLocalScanthread

    Private mLocalRoot As String
    Public ReadOnly Property LocalRoot() As String
        Get
            Return mLocalRoot
        End Get
    End Property

    Public Sub New(root As String)

        mLocalRoot = root

    End Sub

    Private mFcsXmlList = Nothing
    Public ReadOnly Property FcsXmlList() As ArrayList
        Get
            If mFcsXmlList Is Nothing Then ScanThread()
            Return mFcsXmlList
        End Get
    End Property

    Private mFullDivaList = Nothing
    Public ReadOnly Property FullDivaList() As ArrayList
        Get
            If mFullDivaList Is Nothing Then ScanThread()
            Return mFullDivaList
        End Get
    End Property

    Private mServerPathList = Nothing
    Public ReadOnly Property ServerPathList() As ArrayList
        Get
            If mServerPathList Is Nothing Then ScanThread()
            Return mServerPathList
        End Get
    End Property

    Private mArchivedList = Nothing
    Public ReadOnly Property ArchivedList() As ArrayList
        Get
            If mArchivedList Is Nothing Then ScanThread()
            Return mArchivedList
        End Get
    End Property

    Private mUnArchivedList = Nothing
    Public ReadOnly Property UnArchivedList() As ArrayList
        Get
            If mUnArchivedList Is Nothing Then ScanThread()
            Return mUnArchivedList
        End Get
    End Property

    Private mDisplayedDivaList = Nothing
    Public ReadOnly Property DisplayedDivaList() As ArrayList
        Get
            If mDisplayedDivaList Is Nothing Then ScanThread()
            Return mDisplayedDivaList
        End Get
    End Property

    Public Function PathToDivaInfo(path As String) As DivaInfo

        If DivaInfoCacheHash.ContainsKey(path) Then
            PathToDivaInfo = DivaInfoCacheHash(path)
        Else
            PathToDivaInfo = New DivaInfo(path)
            DivaInfoCacheHash.Add(path, PathToDivaInfo)
        End If

    End Function

    Private mNciUserCacheHash As New Hashtable
    Public Property NciUserCacheHash() As Hashtable
        Get
            Return mNciUserCacheHash
        End Get
        Set(ByVal value As Hashtable)
            mNciUserCacheHash = value
        End Set
    End Property

    Public Function PathToNciUser(path As String) As String

        If NciUserCacheHash.ContainsKey(path) Then
            PathToNciUser = NciUserCacheHash(path)
        Else
            PathToNciUser = ""
            Dim tst = New DivaExper(path)
            If tst.AssignedNCIUser IsNot Nothing Then
                PathToNciUser = tst.AssignedNCIUser
                NciUserCacheHash.Add(path, tst.AssignedNCIUser)
            End If

        End If

    End Function

    Public Sub ModifyPathToNciUser(path As String, user As String)

        If NciUserCacheHash.ContainsKey(path) Then
            NciUserCacheHash(path) = user
        Else
            NciUserCacheHash.Add(path, user)
        End If

    End Sub

    Public Event FcsXmlFound(idx As Integer)
    Public Sub TriggerFcsXmlFound(path As String)

        mFcsXmlList.add(path)
        RaiseEvent FcsXmlFound(mFcsXmlList.count - 1)

        Dim tmp As DivaInfo = New DivaInfo(path)
        If tmp.Valid Then
            DivaInfoCacheHash.Add(path, tmp)
            TriggerValidDivaFound(path)
        End If

    End Sub

    Public Event XXFound(path As String)
    Public Sub TriggerXXFound(path As String)

        RaiseEvent XXFound(path)

    End Sub

    Public Event UnArchivedDivaFound(idx As Integer)
    Public Sub TriggerUnArchivedDivaFound(path As String)

        mUnArchivedList.add(path)
        RaiseEvent UnArchivedDivaFound(mUnArchivedList.count - 1)

        PassThruFilter(path)

    End Sub

    Public Event ArchivedDivaFound(idx As Integer)
    Private Sub TriggerArchivedList(path As String)

        mArchivedList.add(path)
        RaiseEvent ArchivedDivaFound(mArchivedList.count - 1)

    End Sub

    Public Event ArchivedServerPathFound(idx As Integer)
    Public Sub TriggerArchivedServerPath(path As String)

        mServerPathList.add(path)
        RaiseEvent ArchivedServerPathFound(mServerPathList.count - 1)

    End Sub

    Public Event CurrentScanEvent(path As String)
    Public Sub TriggerCurrentScanEvent(path As String)

        RaiseEvent CurrentScanEvent(path)

    End Sub

    Public Event DisplayedDivaEvent(path As String)
    Public Sub TriggerDisplayedDivaEvent(path As String)

        RaiseEvent DisplayedDivaEvent(path)

    End Sub

    Public Event ValidDivaFound(idx As Integer)
    Public Sub TriggerValidDivaFound(path As String)

        mFullDivaList.add(path)
        RaiseEvent ValidDivaFound(mFullDivaList.count - 1)

        If PathToDivaInfo(path).ServerExistsFlag Then
            TriggerArchivedServerPath(PathToDivaInfo(path).ServerPath)
            TriggerArchivedList(path)
        Else
            TriggerUnArchivedDivaFound(path)
        End If

    End Sub

    Public Event ScanDoneEvent()
    Public Sub TriggerScanDoneEvent()

        RaiseEvent ScanDoneEvent()

    End Sub

    Private Sub RecursiveScanTree(path As String)

        TriggerCurrentScanEvent(path)
        If System.IO.Directory.GetDirectories(path).Count = 0 Then
            If Not System.IO.Directory.GetFiles(path, "*.xml").Count = 0 Then
                If Not System.IO.Directory.GetFiles(path, "*.fcs").Count = 0 Then
                    TriggerFcsXmlFound(path)
                End If
            End If
        Else
            For Each item In System.IO.Directory.GetDirectories(path)
                RecursiveScanTree(item)
            Next
        End If

    End Sub

    Private Sub ResetAllArrays()

        mFcsXmlList = New ArrayList
        mFullDivaList = New ArrayList
        mArchivedList = New ArrayList
        mUnArchivedList = New ArrayList
        mDisplayedDivaList = New ArrayList
        mServerPathList = New ArrayList

    End Sub

    Private mUserList As ArrayList
    Public ReadOnly Property UserList() As ArrayList
        Get
            Return mUserList
        End Get
    End Property

    Private mNciUserList As ArrayList
    Public ReadOnly Property NciUserList() As ArrayList
        Get
            Return mNciUserList
        End Get
    End Property

    Private mDateList As ArrayList
    Public ReadOnly Property DateList() As ArrayList
        Get
            Return mDateList
        End Get
    End Property

    Private mRunList As ArrayList
    Public ReadOnly Property RunList() As ArrayList
        Get
            Return mRunList
        End Get
    End Property

    Private mServerFlag As ArrayList
    Public ReadOnly Property ServerFlagList() As ArrayList
        Get
            Return mServerFlag
        End Get
    End Property

    Private mReadyFlagList As ArrayList
    Public ReadOnly Property ReadyFlagList() As ArrayList
        Get
            Return mReadyFlagList
        End Get
    End Property

    Private mPathList As ArrayList
    Public ReadOnly Property PathList() As ArrayList
        Get
            Return mPathList
        End Get
    End Property

    Public Sub ReScanPaths()

        mUserList = New ArrayList
        mNciUserList = New ArrayList
        mRunList = New ArrayList
        mDateList = New ArrayList
        mServerFlag = New ArrayList
        mReadyFlagList = New ArrayList
        mPathList = New ArrayList

        For Each path In FullDivaList
            If DivaInfoCacheHash.ContainsKey(path) Then
                If Not DivaInfoCacheHash(path).ServerExistsFlag Then
                    If DivaInfoCacheHash(path).DisplayFlag Then
                        mPathList.Add(path)
                        mUserList.Add(DivaInfoCacheHash(path).User)
                        mNciUserList.Add(DivaInfoCacheHash(path).NciUser)
                        mRunList.Add(DivaInfoCacheHash(path).Run)
                        mDateList.Add(DivaInfoCacheHash(path).DivaDate)
                        mServerFlag.Add(DivaInfoCacheHash(path).ServerExistsFlag)
                        mReadyFlagList.Add(DivaInfoCacheHash(path).ReadyFlag)
                    End If
                End If
            End If
        Next

    End Sub

    Private Sub ScanThread()

        ResetAllArrays()

        RecursiveScanTree(LocalRoot)

        TriggerScanDoneEvent()

    End Sub

    Private DivaScanThread As Threading.Thread
    ' dgp rev 8/31/2010 
    Public Sub LaunchScanThread()

        DivaScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ScanThread))
        DivaScanThread.Name = "Diva Scanner"
        DivaScanThread.Start()

    End Sub

    Private mDaysBack As Integer = 1000
    Public Property DaysBack As Integer
        Get
            Return mDaysBack
        End Get
        Set(ByVal value As Integer)
            mDaysBack = value
        End Set
    End Property

    Private mCurDate As Date = Now()
    Public Property CurDate As Date
        Get
            Return mCurDate
        End Get
        Set(ByVal value As Date)
            mCurDate = value
        End Set
    End Property

    Public ReadOnly Property SinceDate As Date
        Get
            Return CurDate.AddDays(-1 * DaysBack)
        End Get
    End Property

    Private mAllDaysFlag As Boolean = False
    Public Property AllDaysFlag() As Boolean
        Get
            Return mAllDaysFlag
        End Get
        Set(ByVal value As Boolean)
            mAllDaysFlag = value
        End Set
    End Property

    Private Sub PassThruFilter(path As String)

        If AllDaysFlag Then
            TriggerDisplayedDivaEvent(path)
        Else
            If SinceDate.Date.CompareTo(DivaInfoCacheHash(path).DivaDate.Date) <= 0 And CurDate.Date.CompareTo(DivaInfoCacheHash(path).DivaDate.Date) >= 0 Then
                TriggerDisplayedDivaEvent(path)
                DivaInfoCacheHash(path).DisplayFlag = True
            End If
        End If

    End Sub

    Private mDivaInfoCacheHash As Hashtable = New Hashtable
    Public Property DivaInfoCacheHash As Hashtable
        Get
            Return mDivaInfoCacheHash
        End Get
        Set(value As Hashtable)
            mDivaInfoCacheHash = value
        End Set
    End Property

End Class
