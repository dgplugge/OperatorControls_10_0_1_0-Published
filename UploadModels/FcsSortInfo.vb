Public Class FcsSortInfo

    Private mBTIM = Nothing
    Public ReadOnly Property BTIM() As String
        Get
            Return mBTIM
        End Get
    End Property

    Private mFullSpec As String
    Public ReadOnly Property FullSpec() As String
        Get
            Return mFullSpec
        End Get
    End Property

    Private mFilename As String
    Public ReadOnly Property Filename() As String
        Get
            Return mFilename
        End Get
    End Property

    Private mSampleName = Nothing
    Public ReadOnly Property SampleName() As String
        Get
            Return mSampleName
        End Get
    End Property

    Private mSampleNum = Nothing
    Public ReadOnly Property SampleNum() As Integer
        Get
            If mSampleNum Is Nothing Then
                mSampleNum = -1
                Dim num = mSampleNum
                Dim arr = SampleName.Split("_")
                Dim tst = arr(arr.Length - 1)
                If Long.TryParse(tst, num) Then mSampleNum = num
            End If
            Return mSampleNum
        End Get
    End Property

    Private mXXX = Nothing
    Public ReadOnly Property XXX() As String
        Get
            If mXXX Is Nothing Then mXXX = ""
            Return mXXX
        End Get
    End Property

    Private mRunDate = Nothing
    Public ReadOnly Property RunDate() As Date
        Get
            Return mRunDate
        End Get
    End Property

    Private mOriginalFCS As FCS_File
    Public ReadOnly Property OriginalFCS() As FCS_File
        Get
            Return mOriginalFCS
        End Get
    End Property

    Public Sub New(fil As String)

        mFullSpec = fil
        mFilename = System.IO.Path.GetFileName(fil)
        mOriginalFCS = New FCS_File(fil)
        mBTIM = mOriginalFCS.Header("$BTIM")
        mRunDate = mOriginalFCS.Header("$DATE")

        If mOriginalFCS.Header.ContainsKey("TUBE NAME") Then
            mSampleName = mOriginalFCS.Header("TUBE NAME")
        ElseIf mOriginalFCS.Header.ContainsKey("$SMNO") Then
            mSampleName = mOriginalFCS.Header("$SMNO")
        Else
            mSampleName = mFullSpec.ToString.Substring(mFullSpec.Length - 3)
        End If

    End Sub

End Class

