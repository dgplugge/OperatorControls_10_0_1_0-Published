Imports FcsRunDataLocatorModel

Public Class FcsUserRunList

    Private mScanRootList As ArrayList
    Public ReadOnly Property ScanRootList() As ArrayList
        Get
            Return mScanRootList
        End Get
    End Property

    Public Sub New(roots As ArrayList)

        mScanRootList = roots

    End Sub

    Public Sub New(lst As List(Of FcsUserRunInfo))

        mFcsUserRunInfoListSortable = lst
        mUserRunItemList = New FcsUserRunItemLists(lst)

    End Sub

    Private mUserRunItemList As FcsUserRunItemLists
    Public Property UserRunItemList() As FcsUserRunItemLists
        Get
            Return mUserRunItemList
        End Get
        Set(ByVal value As FcsUserRunItemLists)
            mUserRunItemList = value
        End Set
    End Property

    Private Sub ScanEmptyRuns()

        mFcsUserRunInfoEmptyList = New List(Of FcsUserRunInfo)
        If FcsUserRunInfoListSortable IsNot Nothing Then
            For Each item As FcsUserRunInfo In FcsUserRunInfoListSortable
                If System.IO.Directory.GetFiles(item.FullRunPath).Count = 0 Then
                    mFcsUserRunInfoEmptyList.add(item)
                End If
            Next
        End If

    End Sub

    Private mFcsUserRunInfoEmptyList = Nothing
    Public ReadOnly Property FcsUserRunInfoEmptyList() As List(Of FcsUserRunInfo)
        Get
            If mFcsUserRunInfoEmptyList Is Nothing Then ScanEmptyRuns
            Return mFcsUserRunInfoEmptyList
        End Get
    End Property

    Private mFcsUserRunInfoListSortable = Nothing
    Public ReadOnly Property FcsUserRunInfoListSortable() As List(Of FcsUserRunInfo)
        Get
            Return mFcsUserRunInfoListSortable
        End Get
    End Property

    Public Function FilteredList(name As String) As List(Of FcsUserRunInfo)

        FilteredList = New List(Of FcsUserRunInfo)
        For Each item In FcsUserRunInfoListSortable
            If (name.ToUpper = item.RunNameInfo.RunUser.ToUpper) Then
                FilteredList.Add(item)
            End If
        Next

    End Function

    Public Event RunScanEvent(txt As String)
    Public Event RunScanDoneEvent(cnt As Integer)

    Private mScannedFlag As Boolean = False
    Public ReadOnly Property ScannedFlag() As Boolean
        Get
            Return mScannedFlag
        End Get
    End Property

    Private mFcsRunUserXmlStore As FcsRunConfigModel.FcsRunConfigXMLStore
    Public Property FcsRunUserXmlStore() As FcsRunConfigModel.FcsRunConfigXMLStore
        Get
            Return mFcsRunUserXmlStore
        End Get
        Set(ByVal value As FcsRunConfigModel.FcsRunConfigXMLStore)
            mFcsRunUserXmlStore = value
        End Set
    End Property

    ' dgp rev 2020/1/22 Save sortable list to Xml
    Private Sub SaveToXml()


    End Sub

    Private mUserPathList As List(Of String)
    Public Property UserPathList() As List(Of String)
        Get
            Return mUserPathList
        End Get
        Set(ByVal value As List(Of String))
            mUserPathList = value
        End Set
    End Property

    ' dgp rev 2020/1/22 Scan for user runs
    Private Sub UserRunScan()

        If mFcsUserRunInfoListSortable Is Nothing Then
            UserPathList() = New List(Of String)
            mFcsUserRunInfoListSortable = New List(Of FcsUserRunInfo)
            '        mFcsUserRunListDateSort = New List(Of FcsUserRunInfo)
            For Each path In ScanRootList
                Try
                    If (System.IO.Directory.Exists(path)) Then
                        For Each run In System.IO.Directory.GetDirectories(path)
                            ' dgp rev 2020/1/13 skip empty runs
                            If Not System.IO.Directory.GetFiles(run).Count = 0 Then
                                Try
                                    Dim runinfo = New FcsUserRunInfo(run)
                                    UserPathList.Add(run)
                                    '                            runinfo.OriginalRunIndex = mFcsUserRunInfoList.Count
                                    mFcsUserRunInfoListSortable.Add(runinfo)
                                    '                            mFcsUserRunListDateSort.Add(runinfo)
                                    RaiseEvent RunScanEvent(runinfo.FullRunPath)
                                Catch ex As Exception
                                End Try
                            End If
                        Next
                    End If
                Catch ex As Exception
                End Try
            Next
            mScannedFlag = True
            SortByDate()

            SaveToXml()

            '        mFcsUserRunListDateSort.Sort(New FcsUserRunDateComparer)
            mUserRunItemList = New FcsUserRunItemLists(mFcsUserRunInfoListSortable)
        End If
        ' dgp rev 2020/1/13
        RaiseEvent RunScanDoneEvent(mFcsUserRunInfoListSortable.Count)

    End Sub

    Public Sub SortByDate()

        mFcsUserRunInfoListSortable.Sort(New FcsUserRunDateComparer)
        mDateMapToMain = New ArrayList
        mRunMapToMain = New ArrayList
        mDateMapToMain.Add(0)
        mRunMapToMain.Add(0)
        For idx = 1 To mFcsUserRunInfoListSortable.Count
            mFcsUserRunInfoListSortable(idx - 1).OriginalRunIndex = idx
            mDateMapToMain.Add(idx)
        Next
        mFcsUserRunInfoListSortable.Sort(New FcsUserRunComparer)
        For idx = 1 To mFcsUserRunInfoListSortable.Count
            mRunMapToMain.Add(mFcsUserRunInfoListSortable(idx - 1).OriginalRunIndex)
        Next
        mFcsUserRunInfoListSortable.Sort(New FcsUserRunDateComparer)

    End Sub

    Public Sub SortByRun()

        mFcsUserRunInfoListSortable.Sort(New FcsUserRunComparer)
        mDateMapToMain = New ArrayList
        mRunMapToMain = New ArrayList
        mDateMapToMain.Add(0)
        mRunMapToMain.Add(0)
        For idx = 1 To mFcsUserRunInfoListSortable.Count
            mFcsUserRunInfoListSortable(idx - 1).OriginalRunIndex = idx
            mRunMapToMain.Add(idx)
        Next
        mFcsUserRunInfoListSortable.Sort(New FcsUserRunDateComparer)
        For idx = 1 To mFcsUserRunInfoListSortable.Count
            mDateMapToMain.Add(mFcsUserRunInfoListSortable(idx - 1).OriginalRunIndex)
        Next
        mFcsUserRunInfoListSortable.Sort(New FcsUserRunComparer)

    End Sub

    Private mDateMapToMain As ArrayList
    Public ReadOnly Property DateMapToMain() As ArrayList
        Get
            Return mDateMapToMain
        End Get
    End Property

    Private mRunMapToMain As ArrayList
    Public ReadOnly Property RunMapToMain() As ArrayList
        Get
            Return mRunMapToMain
        End Get
    End Property

    Private mScanThread As Threading.Thread
    Public ReadOnly Property ScanThread() As Threading.Thread
        Get
            Return mScanThread
        End Get
    End Property

    Public Sub UserRunScanLaunch()

        mScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf UserRunScan))
        mScanThread.Name = "Start Scan"

        mScanThread.Start()

    End Sub

    Private Class FcsUserRunComparer
        Implements IComparer(Of FcsUserRunInfo)

        Public Function Compare(x As FcsUserRunInfo, y As FcsUserRunInfo) As Integer Implements IComparer(Of FcsUserRunInfo).Compare

            If x.RunNameInfo.RunNum > y.RunNameInfo.RunNum Then Return 1
            If x.RunNameInfo.RunNum < y.RunNameInfo.RunNum Then Return -1
            If x.RunNameInfo.RunNum = y.RunNameInfo.RunNum Then Return 0
            Return -1

        End Function
    End Class

    Private Class FcsUserRunDateComparer
        Implements IComparer(Of FcsUserRunInfo)

        Public Function Compare(x As FcsUserRunInfo, y As FcsUserRunInfo) As Integer Implements IComparer(Of FcsUserRunInfo).Compare

            Try
                Return DateTime.Compare(x.RunNameInfo.NormDate, y.RunNameInfo.NormDate)
                '                If x.RunNameInfo.NormDate < y.RunNameInfo.NormDate Then Return -1
                '                If x.RunNameInfo.NormDate = y.RunNameInfo.NormDate Then Return 0
            Catch ex As Exception
                Return -1
            End Try
            Return -1

        End Function
    End Class
End Class
