Imports System.Security.Cryptography
Imports System.Xml

Public Class DivaExper

    Public Sub New(ByVal path As String)

        If System.IO.Directory.Exists(path) Then
            mFileCount = System.IO.Directory.GetFiles(path).Count
            mLocalPath = path
            mValid_Exper = Validate_Exp()
            mAssignedNCIUser = Nothing
        End If

    End Sub

    Private mSerialNumber = Nothing
    Public ReadOnly Property SerialNumber As String
        Get
            If mSerialNumber Is Nothing Then ExtraInfo()
            Return mSerialNumber
        End Get
    End Property

    Private mXMLExperDate = Nothing
    Public ReadOnly Property XMLExperDate As String
        Get
            If mXMLExperDate Is Nothing Then ExtraInfo()
            Return mXMLExperDate
        End Get
    End Property

    Private mNormExperDate = Nothing
    Public ReadOnly Property NormalExperDate As Date
        Get
            If mNormExperDate Is Nothing Then ExtraInfo()
            Return mNormExperDate
        End Get
    End Property

    Public ReadOnly Property DateddMMyyyy As String
        Get
            Return Format(NormalExperDate, "dd-MMM-yyyy")
        End Get
    End Property
    Public ReadOnly Property Timehhmm As String
        Get
            Return Format(NormalExperDate, "hh!mm")
        End Get
    End Property


    ' dgp rev 2/22/2012 
    Private mRunNum = Nothing
    Public ReadOnly Property RunNum() As Integer
        Get
            If mRunNum Is Nothing Then mValidRun = ValidRunScan()
            Return mRunNum
        End Get
    End Property

    Private mValidRun = Nothing
    Public ReadOnly Property ValidRun() As Boolean
        Get
            If mValidRun Is Nothing Then mValidRun = ValidRunScan()
            Return mValidRun
        End Get
    End Property

    Private mRxxxxx = Nothing
    Public ReadOnly Property Rxxxxx() As String
        Get
            If mRxxxxx Is Nothing Then mValidRun = ValidRunScan()
            Return mRxxxxx
        End Get
    End Property

    Private mSpecimenName = Nothing
    Public ReadOnly Property SpecimenName() As String
        Get
            If mSpecimenName Is Nothing Then mValidRun = ValidRunScan()
            Return mSpecimenName
        End Get
    End Property

    Private Function ValidRunScan() As Boolean

        ValidRunScan = False
        Dim spc_node As XmlNode

        Dim tmpRunNum As Integer = 0

        Dim file_list As New Collection

        Dim run_flag As Boolean = False
        mSpecimenName = ""

        For Each spc_node In BDFacsNode.SelectNodes("experiment/specimen")
            mSpecimenName = spc_node.Attributes.Item(0).Value
            Try
                tmpRunNum = CInt(mSpecimenName.Substring(1))
            Catch ex As Exception
                tmpRunNum = 0
            End Try
            If (mSpecimenName.ToLower.StartsWith("r") And tmpRunNum > 0) Then
                ValidRunScan = True
                mRunNum = tmpRunNum
                Exit For
            End If
        Next
        mRxxxxx = String.Format("R{0:D5}", tmpRunNum)

    End Function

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

    Private mChecksum = Nothing
    Public ReadOnly Property Checksum() As String
        Get
            If mChecksum Is Nothing Then CalculateChecksum()
            Return mChecksum
        End Get
    End Property

    Private mChecksumByteArray = Nothing
    Public ReadOnly Property ChecksumByteArray() As Byte()
        Get
            If mChecksumByteArray Is Nothing Then CalculateChecksum()
            Return mChecksumByteArray
        End Get
    End Property

    Private Sub CalculateChecksum()

        mChecksum = ""
        mExperDiskSpace = 0
        mChecksumByteArray = New Byte() {}
        For Each item In DivaXMLFiles
            Dim fcsfilespec = System.IO.Path.Combine(LocalPath, item)
            If System.IO.File.Exists(fcsfilespec) Then
                Dim CurFcsFile = New FcsFileInfo.FCS_File(fcsfilespec)
                If CurFcsFile.ValidData Then
                    Dim fi = New IO.FileInfo(fcsfilespec)
                    mExperDiskSpace += (fi.Length / 1024 / 1024)
                    Dim addedbytes = MD5Hash.ComputeHash(CurFcsFile.LastFastDataBytes)
                    Dim length = mChecksumByteArray.Length + addedbytes.Length
                    Dim tmp = New Byte(length - 1) {}
                    mChecksumByteArray.CopyTo(tmp, 0)
                    addedbytes.CopyTo(tmp, mChecksumByteArray.Length)
                    mChecksumByteArray = tmp
                End If
            End If
        Next
        mExperDiskSpace = Math.Round(mExperDiskSpace, 2)
        Dim bite As Byte
        Dim NewChecksum = MD5Hash.ComputeHash(mChecksumByteArray)
        For Each bite In NewChecksum
            mChecksum = mChecksum + (String.Format("{0:X2}", bite))
        Next

    End Sub


    Private Sub DetermineFileID()

        mFileID = ""
        Dim XmlFile = System.IO.Directory.GetFiles(LocalPath, "*.xml")


    End Sub

    Private mFileID = Nothing
    Public ReadOnly Property FileID() As String
        Get
            If mFileID Is Nothing Then DetermineFileID()
            Return mFileID
        End Get
    End Property

    Public ReadOnly Property NewUniquePath As String
        Get
            Return String.Format("{0}_{1}_{2}_{3}_{4}", SerialNumber, DateddMMyyyy, Timehhmm, AssignedNCIUser, Rxxxxx)
        End Get
    End Property


    Public ReadOnly Property NewUniqueRootPath As String
        Get
            Return String.Format("{3}\{0}_{1}_{2}_{3}_{4}", SerialNumber, DateddMMyyyy, Timehhmm, AssignedNCIUser, Rxxxxx)
        End Get
    End Property


    Private mExperName = Nothing
    Public ReadOnly Property ExperName As String
        Get
            If mExperName Is Nothing Then ExtraInfo()
            Return mExperName
        End Get
    End Property

    Private mDivaXMLFile = Nothing
    Public ReadOnly Property DivaXMLFile As String
        Get
            If mDivaXMLFile Is Nothing Then Scan_Path()
            Return mDivaXMLFile
        End Get
    End Property

    Private Function ExtraInfo() As Boolean

        ExtraInfo = False
        mSerialNumber = "X"
        mNormExperDate = Now()
        mXMLExperDate = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss")
        mExperName = Environment.GetEnvironmentVariable("Username")

        If Not ValidDivaXML Then Exit Function

        Try

            Dim mDivaXMLLinqDoc = XDocument.Load(DivaXMLFile)

            Dim nci = (From item In mDivaXMLLinqDoc.Descendants("NCI").Attributes("User") Select item).ToList

            If nci.Count = 0 Then
                mAssignedNCIFlag = False
                mAssignedNCIUser = ""
            Else
                mAssignedNCIFlag = True
                mAssignedNCIUser = nci(0).Value
            End If

            Dim sn = (From cytometer In mDivaXMLLinqDoc.Descendants("data_instrument_serial_number")
                      Select cytometer).First
            If sn IsNot Nothing Then mSerialNumber = sn.Value

            Dim dates = (From cytometer In mDivaXMLLinqDoc.Descendants("date")
                         Select cytometer).First
            If dates IsNot Nothing Then
                Try
                    mXMLExperDate = dates.Value
                Catch ex As Exception
                    mXMLExperDate = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss")
                End Try
                Try
                    mNormExperDate = Convert.ToDateTime(mXMLExperDate)
                Catch ex As Exception
                    mNormExperDate = Now()
                End Try
                DivaLogger.Log_Info(String.Format("ExperDate {0}", mXMLExperDate))
                DivaLogger.Log_Info(String.Format("Converted to {0}", mNormExperDate))
            End If

            Dim names = (From cytometer In mDivaXMLLinqDoc.Descendants("experiment").Attributes("name")
                         Select cytometer).First
            If names IsNot Nothing Then
                mExperName = names.Value
            End If

            ExtraInfo = True
        Catch ex As Exception
            ExtraInfo = False

        End Try

    End Function


    Private mAssignedNCIUser = Nothing
    Public ReadOnly Property AssignedNCIUser As String
        Get
            If mAssignedNCIUser Is Nothing Then ExtraInfo()
            Return mAssignedNCIUser
        End Get
    End Property

    Private mAssignedNCIFlag As Boolean = False

    Private mFileCount As Int16
    Public ReadOnly Property AllFileCount As Int16
        Get
            Return mFileCount
        End Get
    End Property

    Private mLocalPath As String
    Public ReadOnly Property LocalPath As String
        Get
            Return mLocalPath
        End Get
    End Property

    Private mValid_Exper = Nothing
    Public ReadOnly Property Valid_Exper() As Boolean
        Get
            If mValid_Exper Is Nothing Then mValid_Exper = Validate_Exp()
            Return mValid_Exper
        End Get
    End Property

    Private mBDFACS_Node As XmlNode = Nothing

    Public ReadOnly Property BDFacsNode As XmlNode
        Get
            If mBDFACS_Node Is Nothing Then Scan_Path()
            Return mBDFACS_Node
        End Get
    End Property

    Private mRealFiles = Nothing
    Public ReadOnly Property RealFiles As ArrayList
        Get
            If mRealFiles Is Nothing Then Scan_Path()
            Return mRealFiles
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


    ' dgp rev 6/20/07 scan the path for XML and FCS files
    Private Sub Scan_Path()

        mRealFiles = New ArrayList
        mDivaXMLFile = ""

        Dim mCurExpFile As String = ""
        Dim item
        Dim doc = New XmlDocument
        mBDFACS_Node = doc.CreateElement("Nothing")

        For Each item In System.IO.Directory.GetFiles(LocalPath)
            If (System.IO.Path.GetExtension(item).ToLower = ".xml") Then
                If (Chk_BDFacs(item)) Then mDivaXMLFile = item
            End If
            If (System.IO.Path.GetExtension(item).ToLower = ".fcs") Then mRealFiles.Add(System.IO.Path.GetFileName(item).ToUpper)
        Next

    End Sub


    Public ReadOnly Property ValidDivaXML As Boolean
        Get
            If (BDFacsNode.Name.ToLower = "bdfacs") Then
                Return BDFacsNode("experiment") IsNot Nothing
            End If
            Return False
        End Get
    End Property

    Private mMissing As New ArrayList
    Public ReadOnly Property Missing As ArrayList
        Get
            Return mMissing
        End Get
    End Property

    Private Sub Extract_XMLFiles()

        Dim tmp_node As XmlNode

        mDivaXMLFiles = New ArrayList
        For Each tmp_node In BDFacsNode.SelectNodes("experiment/specimen/tube/data_filename")
            mDivaXMLFiles.Add(tmp_node.FirstChild.Value.ToUpper)
        Next

    End Sub


    Private mDivaXMLFiles = Nothing
    Public ReadOnly Property DivaXMLFiles As ArrayList
        Get
            If mDivaXMLFiles Is Nothing Then Extract_XMLFiles()
            Return mDivaXMLFiles
        End Get
    End Property

    Private Sub ValidFileScan()

        mValidFCSFiles = New ArrayList
        mMissing = New ArrayList
        If (DivaXMLFiles.Count = 0) Then Exit Sub
        If (RealFiles.Count = 0) Then Exit Sub

        Dim CopyReals As ArrayList = RealFiles

        For Each item In DivaXMLFiles
            If (CopyReals.Contains(item)) Then
                mValidFCSFiles.Add(item)
                ' remove valid files from list
                CopyReals.RemoveAt(CopyReals.IndexOf(item))
            Else
                ' add a missing entry if not found
                mMissing.Add(item)
            End If
        Next

    End Sub

    Private mValidFCSFiles = Nothing
    Public ReadOnly Property ValidFCSFiles As ArrayList
        Get
            If mValidFCSFiles Is Nothing Then ValidFileScan()
            Return mValidFCSFiles
        End Get
    End Property

    Private mStatus As String

    ' dgp rev 5/13/2011 
    Public ReadOnly Property Status As String
        Get
            Return mStatus
        End Get
    End Property

    Private mMessages As New ArrayList
    Public ReadOnly Property Messages As ArrayList
        Get
            Return mMessages
        End Get
    End Property
    Private Function Validate_Exp() As Boolean

        Validate_Exp = False
        Try
            ' exit if no valid XML experiment file
            If (ValidDivaXML) Then
                ' make sure no tubes are missing from XML and 
                ' that no actual FCS files are missing from path
                Validate_Exp = (ValidFCSFiles.Count > 0)
                If (Validate_Exp) Then
                    mMessages.Add("XML Validated")
                    mStatus = "XML Validated"
                Else
                    If (mMissing.Count > 0) Then
                        mMessages.Add("Missing FCS files")
                        mStatus = "Missing FCS files"
                    End If
                End If
            Else
                mMessages.Add("No XML experiment file")
                mStatus = "No XML experiment file"
            End If
        Catch ex As Exception
            Validate_Exp = False
        End Try
        Return Validate_Exp

    End Function

    ' xyzzy
    Public ReadOnly Property AddUser(key As String, newval As String) As Boolean
        Get
            Dim mDivaXMLLinqDoc = XDocument.Load(DivaXMLFile)
            Dim exper = (From item In mDivaXMLLinqDoc.Elements("bdfacs").Elements("experiment") Select item).ToList
            If exper.Count = 0 Then Return False
            Dim nci = (From item In mDivaXMLLinqDoc.Elements("bdfacs").Elements("experiment").Elements("NCI") Select item).ToList
            If nci.Count = 0 Then
                Dim newele As XElement = New XElement("NCI", New XAttribute(key, newval))
                exper(0).Add(newele)
            Else
                exper(0).Elements("NCI").Attributes(key).First.Value = newval
            End If
            mDivaXMLLinqDoc.Save(DivaXMLFile)
            mAssignedNCIUser = Nothing
            Return True
        End Get
    End Property

End Class
