Public Class DivaServerConfig

    Private mUploadPriorityList = Nothing
    Public Property UploadPriorityList() As DivaUploadPriorityList
        Get
            If mUploadPriorityList Is Nothing Then mUploadPriorityList = New DivaUploadPriorityList
            Return mUploadPriorityList
        End Get
        Set(ByVal value As DivaUploadPriorityList)
            mUploadPriorityList = value
        End Set
    End Property

    Private mServerShareInfoList = Nothing
    Public ReadOnly Property ServerShareInfoList(path As String) As ArrayList
        Get
            If mServerShareInfoList Is Nothing Then
                mServerShareInfoList = New ArrayList
                For Each item In UploadPriorityList.RealRemoteExperimentPathsList
                    Dim info = New DivaSingleServerInfo(item)
                    mServerShareInfoList.add(info)
                Next
            End If
            Return mServerShareInfoList
        End Get
    End Property

    Public Sub SaveXDocEndPoints(XDoc As XDocument)

        XDoc.Save(SingleServerShareInfo.RemoteEndPointsXmlFile)

    End Sub

    Public Sub SaveXDocOverview(XDoc As XDocument)

        XDoc.Save(SingleServerShareInfo.DivaOverviewXmlFile)

    End Sub

    Private mDivaTypeConverter As DivaLibrary.DivaTypeConverterClass
    Public Property DivaTypeConverter() As DivaLibrary.DivaTypeConverterClass
        Get
            Return mDivaTypeConverter
        End Get
        Set(ByVal value As DivaLibrary.DivaTypeConverterClass)
            mDivaTypeConverter = value
        End Set
    End Property

    Private mSingleServerShareInfo As DivaSingleServerInfo
    Public Property SingleServerShareInfo() As DivaSingleServerInfo
        Get
            Return mSingleServerShareInfo
        End Get
        Set(ByVal value As DivaSingleServerInfo)
            mSingleServerShareInfo = value
        End Set
    End Property

    Private mRemoteEndPointsXmlFileList = Nothing
    Public ReadOnly Property RemoteEndPointsXmlFileList() As ArrayList
        Get
            If mRemoteEndPointsXmlFileList Is Nothing Then
                mRemoteEndPointsXmlFileList = New ArrayList
                For Each item In UploadPriorityList.RealRemoteExperimentPathsList
                    Dim info As DivaSingleServerInfo = New DivaSingleServerInfo(item)
                    If info.ActiveEndPointsXmlFileExists Then
                        mRemoteEndPointsXmlFileList.Add(DivaLibrary.DivaConstaints.DivaEndPointsListXmlFilename)
                    Else
                        mRemoteEndPointsXmlFileList.Add("Scan Required")
                    End If
                Next
            End If
            Return mRemoteEndPointsXmlFileList
        End Get
    End Property

    Public Sub ResetUploadOverviewXmlFileList()

        mRemoteOverviewXmlFileList = Nothing

    End Sub

    Public Sub ResetUploadEndPointsXmlFileList()

        mRemoteEndPointsXmlFileList = Nothing

    End Sub

    Private mRemoteOverviewXmlFileList = Nothing
    Public ReadOnly Property RemoteOverviewXmlFileList() As ArrayList
        Get
            If mRemoteOverviewXmlFileList Is Nothing Then
                mRemoteOverviewXmlFileList = New ArrayList
                For Each item In UploadPriorityList.RealRemoteExperimentPathsList
                    Dim info As DivaSingleServerInfo = New DivaSingleServerInfo(item)
                    If System.IO.File.Exists(info.RemoteDivaOverviewXmlFile) Then
                        mRemoteOverviewXmlFileList.Add(DivaLibrary.DivaConstaints.DivaOverviewXmlFilename)
                    Else
                        mRemoteOverviewXmlFileList.Add("Scan Required")
                    End If
                Next
            End If
            Return mRemoteOverviewXmlFileList
        End Get
    End Property

End Class
