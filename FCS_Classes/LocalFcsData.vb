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

    Private mMyFcsUpload As FCS_Classes.FCSUpload
    Public Property MyFcsUpload() As FCS_Classes.FCSUpload
        Get
            Return mMyFcsUpload
        End Get
        Set(ByVal value As FCS_Classes.FCSUpload)
            mMyFcsUpload = value
        End Set
    End Property

    Private mMyCacheRun As FCS_Classes.FCSRun
    Public Property MyCacheRun() As FCS_Classes.FCSRun
        Get
            Return mMyCacheRun
        End Get
        Set(ByVal value As FCS_Classes.FCSRun)
            mMyCacheRun = value
        End Set
    End Property

    Public Sub ProcessNewData()

        MyFcsUpload.Evaluate_Path(Prev_Path)
        MyCacheRun = FCS_Classes.FCSUpload.CacheRun

        FormServerVerify = New ServerVerify(Prev_Path)
        If Not FormServerVerify.ExistingDataList.Count = 0 Then
            '            Dim insVerify As New frmVerify
            '            insVerify.FormUpload = MasterUpload
            '            insVerify.ShowDialog()
        End If

    End Sub



End Class
