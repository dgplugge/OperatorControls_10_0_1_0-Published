Imports DivaExperModel

Public Class DivaLocalScan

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
    Public ReadOnly Property FcsXmlList() As List(Of String)
        Get
            If mFcsXmlList Is Nothing Then ScanThread()
            Return mFcsXmlList
        End Get
    End Property

    Private mFullDivaList = Nothing
    Public ReadOnly Property FullDivaList() As List(Of String)
        Get
            If mFullDivaList Is Nothing Then ScanThread()
            Return mFullDivaList
        End Get
    End Property

    Public Event FcsXmlFound(path As String)
    Public Sub TriggerFcsXmlFound(path As String)

        mFcsXmlList.add(path)
        RaiseEvent FcsXmlFound(mFcsXmlList.count - 1)

        Dim tmp As DivaExperInfo = New DivaExperInfo(path)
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

        PassThruFilter(path)

    End Sub

    Public Event ArchivedDivaFound(idx As Integer)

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

    End Sub

    Public Event ScanDoneEvent()
    Public Sub TriggerScanDoneEvent()

        RaiseEvent ScanDoneEvent()

    End Sub

    Private Sub RecursiveScanTree(path As String)

        '        TriggerCurrentScanEvent(path)
        If System.IO.Directory.GetDirectories(path).Count = 0 Then
            If Not System.IO.Directory.GetFiles(path, "*.xml").Count = 0 Then
                If Not System.IO.Directory.GetFiles(path, "*.fcs").Count = 0 Then
                    mFcsXmlList.add(path)
                    RaiseEvent FcsXmlFound(path)
                End If
            End If
        Else
            For Each item In System.IO.Directory.GetDirectories(path)
                RecursiveScanTree(item)
            Next
        End If

    End Sub

    Private Sub ResetAllArrays()

        mFcsXmlList = New List(Of String)
        mFullDivaList = New List(Of String)

    End Sub

    Private mUserList As List(Of String)
    Public ReadOnly Property UserList() As List(Of String)
        Get
            Return mUserList
        End Get
    End Property

    Private mNciUserList As List(Of String)
    Public ReadOnly Property NciUserList() As List(Of String)
        Get
            Return mNciUserList
        End Get
    End Property

    Private mDateList As List(Of String)
    Public ReadOnly Property DateList() As List(Of String)
        Get
            Return mDateList
        End Get
    End Property

    Private mRunList As List(Of String)
    Public ReadOnly Property RunList() As List(Of String)
        Get
            Return mRunList
        End Get
    End Property

    Private mServerFlag As List(Of String)
    Public ReadOnly Property ServerFlagList() As List(Of String)
        Get
            Return mServerFlag
        End Get
    End Property

    Private mReadyFlagList As List(Of String)
    Public ReadOnly Property ReadyFlagList() As List(Of String)
        Get
            Return mReadyFlagList
        End Get
    End Property

    Private mPathList As List(Of String)
    Public ReadOnly Property PathList() As List(Of String)
        Get
            Return mPathList
        End Get
    End Property

    Public Sub ReScanPaths()

        mUserList = New List(Of String)
        mNciUserList = New List(Of String)
        mRunList = New List(Of String)
        mDateList = New List(Of String)
        mServerFlag = New List(Of String)
        mReadyFlagList = New List(Of String)
        mPathList = New List(Of String)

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
