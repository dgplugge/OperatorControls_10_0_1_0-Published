

Imports System.Security.Cryptography
Imports System.Xml

Public Class DivaChecksumInfo

    Private mChecksum = Nothing
    Public ReadOnly Property Checksum As String
        Get
            If mChecksum Is Nothing Then CalculateChecksum()
            Return mChecksum
        End Get
    End Property

    Private mDivaExperPath = Nothing
    Public ReadOnly Property DivaExperPath As String
        Get
            Return mDivaExperPath
        End Get
    End Property

    Private mExperDiskSpace = Nothing
    Public ReadOnly Property ExperDiskSpace As Integer
        Get
            If mExperDiskSpace Is Nothing Then CalculateChecksum()
            Return mExperDiskSpace
        End Get
    End Property

    Public Sub New(path As String, chk As String)

        mDivaExperPath = path
        mChecksum = chk

    End Sub

    Private mMD5Hash As New MD5CryptoServiceProvider
    Public Property MD5Hash() As MD5CryptoServiceProvider
        Get
            Return mMD5Hash
        End Get
        Set(ByVal value As MD5CryptoServiceProvider)
            mMD5Hash = value
        End Set
    End Property

    Private mRealFiles = Nothing
    Public ReadOnly Property RealFiles As List(Of String)
        Get
            If mRealFiles Is Nothing Then Scan_Path()
            Return mRealFiles
        End Get
    End Property

    Private mDivaXMLFile = Nothing
    Public ReadOnly Property DivaXMLFile As String
        Get
            If mDivaXMLFile Is Nothing Then Scan_Path()
            Return mDivaXMLFile
        End Get
    End Property

    Private mDivaXMLDoc As System.Xml.XmlDocument
    Public ReadOnly Property DivaXMLDoc() As System.Xml.XmlDocument
        Get
            Return mDivaXMLDoc
        End Get
    End Property

    Private Function Chk_BDFacs(ByVal spec As String) As Boolean

        Chk_BDFacs = False

        Try
            Dim test = New System.Xml.XmlDocument
            Dim node As System.Xml.XmlNodeList
            test.Load(spec)
            node = test.SelectNodes("bdfacs")
            If (node.Count > 0) Then
                Chk_BDFacs = True
                mBDFACS_Node = node.Item(0)
                mDivaXMLDoc = test
            End If
        Catch ex As Exception
            Chk_BDFacs = False
        End Try

    End Function

    Private Sub Scan_Path()

        mRealFiles = New List(Of String)
        mDivaXMLFile = ""

        Dim mCurExpFile As String = ""
        Dim item
        Dim doc = New XmlDocument
        mBDFACS_Node = doc.CreateElement("Nothing")

        For Each item In System.IO.Directory.GetFiles(DivaExperPath)
            If (System.IO.Path.GetExtension(item).ToLower = ".xml") Then
                If (Chk_BDFacs(item)) Then mDivaXMLFile = item
            End If
            If (System.IO.Path.GetExtension(item).ToLower = ".fcs") Then mRealFiles.Add(System.IO.Path.GetFileName(item).ToUpper)
        Next

    End Sub

    Private mBDFACS_Node As XmlNode = Nothing
    Public ReadOnly Property BDFacsNode As XmlNode
        Get
            If mBDFACS_Node Is Nothing Then Scan_Path()
            Return mBDFACS_Node
        End Get
    End Property

    Private Sub Extract_XMLFiles()

        Dim tmp_node As XmlNode

        mDivaXMLFiles = New List(Of String)
        For Each tmp_node In BDFacsNode.SelectNodes("experiment/specimen/tube/data_filename")
            mDivaXMLFiles.Add(tmp_node.FirstChild.Value.ToUpper)
        Next

    End Sub


    Private mDivaXMLFiles = Nothing
    Public ReadOnly Property DivaXMLFiles As List(Of String)
        Get
            If mDivaXMLFiles Is Nothing Then Extract_XMLFiles()
            Return mDivaXMLFiles
        End Get
    End Property

    Private Sub CalculateChecksum()

        mChecksum = ""
        mExperDiskSpace = 0
        Dim ByteTallyArray = New Byte() {}
        For Each item In DivaXMLFiles
            Dim fcsfilespec = System.IO.Path.Combine(mDivaExperPath, item)
            If System.IO.File.Exists(fcsfilespec) Then
                Dim CurFcsFile = New FcsFileInfo.FCS_File(fcsfilespec)
                If CurFcsFile.ValidData Then
                    Dim fi = New IO.FileInfo(fcsfilespec)
                    mExperDiskSpace += (fi.Length / 1024 / 1024)
                    Dim addedbytes = MD5Hash.ComputeHash(CurFcsFile.LastFastDataBytes)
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


End Class
