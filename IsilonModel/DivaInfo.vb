Public Class DivaInfo

    Public ReadOnly Property UniquePath As String
        Get
            Return String.Format("{0}\{1}\{2}\{3}\{4}", SerialNumber, Year, DateYYYYMMDD, NciUser, Run)
        End Get
    End Property

    Public ReadOnly Property DateYYYYMMDD As String
        Get
            Return Format(DivaDate, "yyyyMMdd")
        End Get
    End Property

    Public ReadOnly Property Year As String
        Get
            Return Format(DivaDate, "yyyy")
        End Get
    End Property

    Private mServerSearched As Boolean = False
    Public Property ServerSearched() As Boolean
        Get
            Return mServerSearched
        End Get
        Set(ByVal value As Boolean)
            mServerSearched = value
        End Set
    End Property

    Private mSerialNumber As String = ""
    Public ReadOnly Property SerialNumber As String
        Get
            Return mSerialNumber
        End Get
    End Property

    Private mRun As String = ""
    Public ReadOnly Property Run() As String
        Get
            Return mRun
        End Get
    End Property

    Private mDivaDate = Nothing
    Public ReadOnly Property DivaDate() As Date
        Get
            Return mDivaDate
        End Get
    End Property

    Private mUser As String = ""
    Public ReadOnly Property User() As String
        Get
            Return mUser
        End Get
    End Property

    Private mNciUser As String = ""
    Public Property NciUser() As String
        Get
            Return mNciUser
        End Get
        Set(value As String)
            mNciUser = value
        End Set
    End Property

    Public ReadOnly Property UserAssignedFlag() As Boolean
        Get
            Return Not NciUser = ""
        End Get
    End Property

    Private mLocalPath As String = ""
    Public ReadOnly Property LocalPath() As String
        Get
            Return mLocalPath
        End Get
    End Property

    Public Sub AbsoluteIsilonScan()

        '       If UserAssignedFlag Then
        '           mServerSearched = True
        '           For Each root In ServerConfigLibrary.ServerPaths.ServerExperimentsList
        '               Dim tst = System.IO.Path.Combine(root, UniquePath)
        '               If System.IO.Directory.Exists(tst) Then
        '                   mServerPath = tst
        '                   Exit For
        '               End If
        '           Next
        '       End If

    End Sub

    Public Sub InitScanServer()

        mServerPath = ""
        If Not ServerSearched Then
            AbsoluteIsilonScan()
        End If

    End Sub

    Private mServerPath = Nothing
    Public Property ServerPath() As String
        Get
            If mServerPath Is Nothing Then InitScanServer()
            Return mServerPath
        End Get
        Set(value As String)
            mServerPath = value
        End Set
    End Property

    Public ReadOnly Property ServerExistsFlag() As Boolean
        Get
            Return Not ServerPath = ""
        End Get
    End Property

    Public ReadOnly Property ReadyFlag As Boolean
        Get
            Return Not ServerExistsFlag And UserAssignedFlag
        End Get
    End Property

    Private mDisplayFlag As Boolean = False
    Public Property DisplayFlag() As String
        Get
            Return mDisplayFlag
        End Get
        Set(value As String)
            mDisplayFlag = value
        End Set
    End Property

    Private mValid As Boolean = False
    Public ReadOnly Property Valid() As String
        Get
            Return mValid
        End Get
    End Property

    Public Sub New(path As String)

        mLocalPath = path

        Try
            Dim tmp As DivaXmlApi = New DivaXmlApi(path)
            mUser = tmp.ExperName
            mSerialNumber = tmp.SerialNumber
            If tmp.AssignedNCIFlag Then mNciUser = tmp.NciUser
            mRun = tmp.Run
            mDivaDate = tmp.NormExperDate.ToString
            mValid = tmp.ValidDivaXml
        Catch ex As Exception
            mValid = False
        End Try
    End Sub

End Class

