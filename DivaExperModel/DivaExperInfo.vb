Imports System.Security.Cryptography
Imports System.Xml

Public Class DivaExperInfo

    Public ReadOnly Property UniquePath As String
        Get
            Return String.Format("{0}\{1}\{2}\{3}\{4}", SerialNumber, Year, DateYYYYMMDD, NciUser, Rxxxxx)
        End Get
    End Property

    Public ReadOnly Property DateYYYYMMDD As String
        Get
            Return Format(DivaDate, "yyyyMMdd")
        End Get
    End Property

    Public ReadOnly Property DateNameFormat As String
        Get
            Return Format(DivaDate, "yyyy-MMM-dd")
        End Get
    End Property

    Public ReadOnly Property TimeNameFormat As String
        Get
            Return Format(DivaDate, "hh!mm")
        End Get
    End Property

    Public ReadOnly Property ExperDate As DateTime
        Get
            Return DivaDate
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

    Private mRxxxxx As String = ""
    Public ReadOnly Property Rxxxxx() As String
        Get
            Return mRxxxxx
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
    Public ReadOnly Property Valid() As Boolean
        Get
            Return mValid
        End Get
    End Property

    Private mMD5Hash As New MD5CryptoServiceProvider
    Public Property MD5Hash() As MD5CryptoServiceProvider
        Get
            Return mMD5Hash
        End Get
        Set(ByVal value As MD5CryptoServiceProvider)
            mMD5Hash = value
        End Set
    End Property

    Private mExperDiskSpace = Nothing
    Public ReadOnly Property ExperDiskSpace() As Double
        Get
            If mExperDiskSpace Is Nothing Then CalculateChecksum()
            Return mExperDiskSpace
        End Get
    End Property

    Private mDivaXMLFiles = Nothing
    Public ReadOnly Property DivaXMLFiles As List(Of String)
        Get
            If mDivaXMLFiles Is Nothing Then
                Dim tmp As DivaXmlApi = New DivaXmlApi(LocalPath)
                mDivaXMLFiles = tmp.DivaXMLFiles

            End If
            Return mDivaXMLFiles
        End Get
    End Property

    Private Sub CalculateChecksum()

        mChecksum = ""
        mExperDiskSpace = 0
        Dim ByteTallyArray = New Byte() {}
        For Each item In DivaXMLFiles
            Dim fcsfilespec = System.IO.Path.Combine(LocalPath, item)
            If System.IO.File.Exists(fcsfilespec) Then
                Dim CurFcsFile = New FcsFileInfo.FCS_File(fcsfilespec)
                If CurFcsFile.ValidData Then
                    Dim fi = New IO.FileInfo(fcsfilespec)
                    mExperDiskSpace += (fi.Length / 1024 / 1024)
                    Dim LastFcsBlocks = CurFcsFile.LastFastDataBytes
                    Dim addedbytes = MD5Hash.ComputeHash(LastFcsBlocks)
                    Dim length = ByteTallyArray.Length + addedbytes.Length
                    Dim tmp = New Byte(length - 1) {}
                    ByteTallyArray.CopyTo(tmp, 0)
                    addedbytes.CopyTo(tmp, ByteTallyArray.Length)
                    ByteTallyArray = tmp
                End If
            End If
        Next
        mExperDiskSpace = Math.Round(mExperDiskSpace, 2)
        Dim bite As Byte
        Dim NewChecksum = MD5Hash.ComputeHash(ByteTallyArray)
        For Each bite In NewChecksum
            mChecksum = mChecksum + (String.Format("{0:X2}", bite))
        Next

    End Sub


    Private mChecksum = Nothing
    Public ReadOnly Property Checksum As String
        Get
            If mChecksum Is Nothing Then CalculateChecksum()
            Return mChecksum
        End Get
    End Property

    Private Sub ParseRunNum()

        mRunNum = 0
        Try
            If Rxxxxx.Substring(0, 1).ToLower = "r" Then
                If Long.TryParse(Rxxxxx.Substring(1, 5), mRunNum) Then

                End If
            End If

        Catch ex As Exception

        End Try

    End Sub

    Private mRunNum = Nothing
    Public ReadOnly Property RunNum() As Integer
        Get
            If mRunNum Is Nothing Then ParseRunNum()
            Return mRunNum
        End Get
    End Property

    Private mExperName = Nothing
    Public ReadOnly Property ExperName() As String
        Get
            Return mExperName
        End Get
    End Property

    Public Sub New(path As String)

        mLocalPath = path.Trim

        Try
            Dim tmp As DivaXmlApi = New DivaXmlApi(mLocalPath)
            mUser = tmp.ExperName
            mExperName = tmp.ExperName
            mSerialNumber = tmp.SerialNumber
            If tmp.AssignedNCIFlag Then mNciUser = tmp.NciUser
            mRxxxxx = tmp.Rxxxxx
            mDivaDate = tmp.NormExperDate.ToString
            mValid = tmp.ValidDivaXml
        Catch ex As Exception
            mValid = False
        End Try
    End Sub



    Public Sub New(usr As String, rn As String, cyt As String, ed As Date, path As String, chk As String, sz As Integer)

        mLocalPath = path
        Dim tmp As DivaXmlApi = New DivaXmlApi(mLocalPath)
        mUser = usr
        mRxxxxx = rn
        mSerialNumber = cyt
        mDivaDate = ed.ToString("yyyy-MM-ddTHH:mm:ss")
        mChecksum = chk
        mExperDiskSpace = sz

    End Sub

End Class

