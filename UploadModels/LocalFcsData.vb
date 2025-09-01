Public Class LocalFcsData

    Private mInvalidFlag As Boolean = True
    Public ReadOnly Property InvalidFlag() As Boolean
        Get
            Return mInvalidFlag
        End Get
    End Property

    Public Sub New(path As String)

        If System.IO.Directory.Exists(path) Then
            mPrev_Path = path
            mInvalidFlag = System.IO.Directory.GetFiles(path, "*.fcs").Length = 0
        End If

    End Sub

    Private mPrev_Path As String
    Public ReadOnly Property Prev_Path() As String
        Get
            Return mPrev_Path
        End Get
    End Property

    Private FormServerVerify As ServerVerify
    ' dgp rev 5/28/09 Process the newly selected data

    Private mMyFcsUpload As FCSUpload
    Public Property MyFcsUpload() As FCSUpload
        Get
            Return mMyFcsUpload
        End Get
        Set(ByVal value As FCSUpload)
            mMyFcsUpload = value
        End Set
    End Property

    Private mMyCacheRun As FCSRun
    Public Property MyCacheRun() As FCSRun
        Get
            Return mMyCacheRun
        End Get
        Set(ByVal value As FCSRun)
            mMyCacheRun = value
        End Set
    End Property

    Public Sub ProcessNewData()

        MyFcsUpload.Evaluate_Path(Prev_Path)
        MyCacheRun = UploadModels.LocalCache.CacheRun

        FormServerVerify = New ServerVerify(Prev_Path)
        'If Not FormServerVerify.ExistingDataList.Count = 0 Then
        '    '            Dim insVerify As New frmVerify
        '    '            insVerify.FormUpload = MasterUpload
        '    '            insVerify.ShowDialog()
        'End If

    End Sub



End Class
