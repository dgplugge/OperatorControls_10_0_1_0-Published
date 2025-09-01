Public Class SourceCodeScan

    Private mRoot As String
    Public ReadOnly Property Root() As String
        Get
            Return mRoot
        End Get
    End Property

    Public Sub New(root As String)

        mRoot = root

    End Sub

    Private mScanThread As Threading.Thread
    Public Sub LaunchScanThread()

        mScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ScanThread))
        mScanThread.Name = "Software Logging"

        ' dgp rev 10/19/09 Reinsert the event handler
        '        AddHandler objPVW.ExitedEvent, AddressOf ProcessDone

        mScanThread.Start()

    End Sub

    Private mSourceCodePathList As List(Of SourceCodeInfo)
    Public Property SourceCodePathList As List(Of SourceCodeInfo)
        Get
            Return mSourceCodePathList
        End Get
        Set(value As List(Of SourceCodeInfo))
            mSourceCodePathList = value
        End Set
    End Property

    Public Event ScanFullSpecFoundEvent(path As String)

    Private mCurrentInfo As SourceCodeModel.SourceCodeInfo
    Public Property CurrentInfo() As SourceCodeModel.SourceCodeInfo
        Get
            Return mCurrentInfo
        End Get
        Set(ByVal value As SourceCodeModel.SourceCodeInfo)
            mCurrentInfo = value
        End Set
    End Property

    Private prodc As SourceCodeModel.SourceCodeComparer = New SourceCodeModel.SourceCodeComparer()

    Public Sub RecursiveScan(path As String)

        If System.IO.Directory.Exists(path) Then

            If Not System.IO.Directory.GetFiles(path, "*.vbproj").Count = 0 Then
                For Each item In System.IO.Directory.GetFiles(path, "*.vb")
                    RaiseEvent ScanFullSpecFoundEvent(item)
                    CurrentInfo = New SourceCodeInfo(item)

                    If mSourceCodePathList.Contains(CurrentInfo, prodc) Then

                        Dim indexFound = (From n In mSourceCodePathList
                                          Where n.CurrentFilename = CurrentInfo.CurrentFilename And n.CurrentFolder = CurrentInfo.CurrentFolder
                                          Select mSourceCodePathList.IndexOf(n)).FirstOrDefault()

                        If mSourceCodePathList(indexFound).CurrentDate < CurrentInfo.CurrentDate Then mSourceCodePathList(indexFound) = CurrentInfo
                    Else
                        mSourceCodePathList.Add(CurrentInfo)
                    End If
                Next
            Else
                If Not System.IO.Directory.GetDirectories(path).Count = 0 Then
                    For Each item In System.IO.Directory.GetDirectories(path)
                        RecursiveScan(item)
                    Next
                End If
            End If

        End If

    End Sub

    Private mPersistentList = Nothing
    Public Property PersistentList() As UtilityHubClass.PersistentXmlList
        Get
            Return mPersistentList
        End Get
        Set(value As UtilityHubClass.PersistentXmlList)
            mPersistentList = value
        End Set
    End Property

    Private mFileSpec As String
    Public ReadOnly Property FileSpec() As String
        Get
            If mFileSpec Is Nothing Then mFileSpec = System.IO.Path.Combine(Root, "SourceCodeList.xml")
            Return mFileSpec
        End Get
    End Property

    Private Sub ScanThread()

        mSourceCodePathList = New List(Of SourceCodeInfo)
        If System.IO.File.Exists(FileSpec) Then
            PersistentList = New UtilityHubClass.PersistentXmlList(FileSpec)
            For Each item In PersistentList.PathList
                mSourceCodePathList.Add(New SourceCodeInfo(item))
            Next
        Else
            RecursiveScan(Root)

            Dim tmp As ArrayList = New ArrayList

            For Each item In mSourceCodePathList
                tmp.Add(item.CurrentSpec)
            Next
            PersistentList = New UtilityHubClass.PersistentXmlList(FileSpec)
            PersistentList.SetList(tmp)
            PersistentList.Save()
        End If

    End Sub

End Class
