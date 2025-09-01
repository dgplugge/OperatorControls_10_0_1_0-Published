Public Class DivaArchiveLocation

    Private mDivaArchiveConfigXml As String
    Public Property DivaArchiveConfigXml() As String
        Get
            Return mDivaArchiveConfigXml
        End Get
        Set(ByVal value As String)
            mDivaArchiveConfigXml = value
        End Set
    End Property

    Private mDivaArchiveConfigDoc As XElement
    Public Property DivaArchiveConfigDoc() As XElement
        Get
            Return mDivaArchiveConfigDoc
        End Get
        Set(ByVal value As XElement)
            mDivaArchiveConfigDoc = value
        End Set
    End Property

    Private mUploadList = Nothing
    Public ReadOnly Property UploadList() As DivaUploadPriorityList
        Get
            If mUploadList Is Nothing Then mUploadList = New DivaUploadPriorityList
            Return mUploadList
        End Get
    End Property

    Public Sub Save()

        UploadList.ReadOnlyInfo.SaveRemoteUploadPriorityListXml()

    End Sub

    Private Sub ReadXmlList()

        mDivaArchiveLocationList = New ArrayList
        If UploadList.ReadOnlyInfo.FixedUploadPriorityList Is Nothing Then
            UploadList.ReadOnlyInfo.MutableUploadPriorityList = ServerConfigLibrary.ServerPaths.ServerExperimentsList
            UploadList.ReadOnlyInfo.SaveRemoteUploadPriorityListXml()
            mUploadList = New DivaUploadPriorityList
        End If
        If UploadList.ReadOnlyInfo.FixedUploadPriorityList IsNot Nothing Then mDivaArchiveLocationList = UploadList.ReadOnlyInfo.FixedUploadPriorityList

    End Sub

    Private mDivaArchiveLocationList = Nothing
    Public ReadOnly Property DivaArchiveLocationList() As ArrayList
        Get
            If mDivaArchiveLocationList Is Nothing Then ReadXmlList()
            Return mDivaArchiveLocationList
        End Get
    End Property


    Private mRemoteDatabaseFilename = "DivaArchiveConfiguration.Xml"
    Public ReadOnly Property RemoteDatabaseFilename() As String
        Get
            Return mRemoteDatabaseFilename
        End Get
    End Property

    Private Sub FindCurrent()

        mCurrentDivaArchiveRoot = ""
        For idx = 0 To DivaArchiveLocationFree.Count - 1
            If DivaArchiveLocationFree(idx) > UploadList.ReadOnlyInfo.ShareMinimum Then
                mCurrentDivaArchiveRoot = DivaArchiveLocationList(idx)
                Exit For
            End If
        Next

    End Sub

    Private mCurrentDivaArchiveRoot = Nothing
    Public ReadOnly Property CurrentDivaArchiveRoot() As String
        Get
            If mCurrentDivaArchiveRoot Is Nothing Then FindCurrent()
            Return mCurrentDivaArchiveRoot
        End Get
    End Property

    Private mLargestDivaArchiveRoot = Nothing
    Public ReadOnly Property LargestDivaArchiveRoot() As String
        Get
            If mLargestDivaArchiveRoot Is Nothing Then ScanFreeSpace()
            Return mLargestDivaArchiveRoot
        End Get
    End Property

    Private mDivaArchiveLocationFree = Nothing
    Public ReadOnly Property DivaArchiveLocationFree() As ArrayList
        Get
            If mDivaArchiveLocationFree Is Nothing Then ScanFreeSpace()
            Return mDivaArchiveLocationFree
        End Get
    End Property

    Private Sub ScanFreeSpace()

        mDivaArchiveLocationFree = New ArrayList
        mLargestDivaArchiveRoot = ""
        If Not DivaArchiveLocationList.Count = 0 Then
            mLargestDivaArchiveRoot = DivaArchiveLocationList(0)
            Dim large = ServerConfigLibrary.ServerDiskInfo.SharePathFree(mLargestDivaArchiveRoot)
            mDivaArchiveLocationFree.Add(large)
            For idx = 1 To DivaArchiveLocationList.Count - 1
                Dim tstpath = DivaArchiveLocationList(idx)
                Dim tstsize = ServerConfigLibrary.ServerDiskInfo.SharePathFree(tstpath)
                mDivaArchiveLocationFree.Add(tstsize)
                If tstsize > large Then
                    large = tstsize
                    mLargestDivaArchiveRoot = tstpath
                End If
            Next

        End If

    End Sub

    Private mDivaArchiveDiskMinimum As Double
    Public Property DivaArchiveDiskMinimum() As Double
        Get
            Return mDivaArchiveDiskMinimum
        End Get
        Set(ByVal value As Double)
            mDivaArchiveDiskMinimum = value
        End Set
    End Property

    Public Sub New()



    End Sub

End Class
