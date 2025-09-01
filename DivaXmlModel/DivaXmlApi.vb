Imports System.Net.Mime.MediaTypeNames

Public Class DivaXmlApi

    Public Sub New(path As String)

        Dim att = System.IO.File.GetAttributes(path)
        If att And IO.FileAttributes.Directory = IO.FileAttributes.Directory Then
            If Not System.IO.Directory.GetFiles(path, "*.xml").Count = 0 Then
                For Each item In System.IO.Directory.GetFiles(path, "*.xml")
                    If Chk_BDFacs(item) Then
                        mDivaXmlSpec = item
                        mDivaXmlDoc = XDocument.Load(item)
                        mValidDivaXml = True
                        mDivaPath = path
                        Exit For
                    End If
                Next
            End If
        Else
            If Chk_BDFacs(path) Then
                mDivaXmlSpec = path
                mDivaXmlDoc = XDocument.Load(path)
                mDivaPath = System.IO.Path.GetDirectoryName(path)
                mValidDivaXml = True
            End If
        End If

    End Sub

    Private mIsDiva = Nothing
    Public ReadOnly Property IsDiva() As Boolean
        Get
            If mIsDiva Is Nothing Then

            End If
            Return mIsDiva
        End Get
    End Property

    Private mTestNode As System.Xml.XmlDocument
    Public Property TestNode() As System.Xml.XmlDocument
        Get
            Return mTestNode
        End Get
        Set(ByVal value As System.Xml.XmlDocument)
            mTestNode = value
        End Set
    End Property

    ' dgp rev 6/20/07 is the XML file a BDFacs
    Private Function Chk_BDFacs(ByVal spec As String) As Boolean

        Chk_BDFacs = False

        Try
            TestNode = New System.Xml.XmlDocument
            Dim node As System.Xml.XmlNodeList
            TestNode.Load(spec)
            node = TestNode.SelectNodes("bdfacs")
            If (node.Count > 0) Then
                Chk_BDFacs = True
            End If
        Catch ex As Exception
            Chk_BDFacs = False
        End Try

    End Function

    Private Sub ScanFcsFiles()

        mFcsFileList = New List(Of String)
        If ValidDivaXml Then
            Dim tmp = (From item In DivaXmlDoc.Elements("bdfacs").Elements("experiment").Elements("specimen").Elements("tube").Elements("data_filename") Select item).ToList
            For Each tmp_node In tmp
                mFcsFileList.Add(tmp_node.Value.ToUpper)
            Next

            'For Each tmp_node In TestNode.SelectNodes("experiment/specimen/tube/data_filename")
            '    mFcsFileList.Add(tmp_node.FirstChild.Value.ToUpper)
            'Next
        End If

    End Sub

    Private Sub ScanTubeTimeInfo()

        mDivaTubeTimeInfoList = New List(Of DivaTubeTimeInfo)
        If ValidDivaXml Then
            For Each tmp_node In TestNode.SelectNodes("bdfacs/experiment/specimen/tube")
                mDivaTubeTimeInfoList.Add(New DivaTubeTimeInfo(tmp_node))
            Next
        End If

    End Sub

    Private mDivaTubeTimeInfoList = Nothing
    Public ReadOnly Property DivaTubeTimeInfoList() As List(Of DivaTubeTimeInfo)
        Get
            If mDivaTubeTimeInfoList Is Nothing Then ScanTubeTimeInfo()
            Return mDivaTubeTimeInfoList
        End Get
    End Property


    Private mFcsFileList = Nothing
    Public ReadOnly Property FcsFileList() As List(Of String)
        Get
            If mFcsFileList Is Nothing Then ScanFcsFiles()
            Return mFcsFileList
        End Get
    End Property

    Private Property mDivaXmlSpec As String
    Public Property DivaXmlSpec() As String
        Get
            Return mDivaXmlSpec
        End Get
        Set(ByVal value As String)
            mDivaXmlSpec = value
        End Set
    End Property

    Private mRunNum
    Private mRxxxxx
    Public ReadOnly Property Rxxxxx As String
        Get
            ScanRun()
            Return mRxxxxx
        End Get
    End Property
    Private mValidRun

    ' dgp rev 2/22/2012 
    Private Sub ScanRun()

        Dim spc_node
        Dim test As String

        Dim RunNum As Integer

        Dim file_list As New Collection

        Dim run_flag As Boolean = False

        Dim nci = (From item In DivaXmlDoc.Descendants("specimen").Attributes("name") Select item).ToList

        For Each spc_node In nci
            test = spc_node.value
            Try
                If test.Substring(0, 1).ToLower = "r" Then
                    If test.Substring(0, 3).ToLower = "run" Then
                        RunNum = CInt(test.Substring(3))
                    Else
                        RunNum = CInt(test.Substring(1))
                    End If
                    mValidRun = True
                    mRunNum = RunNum
                    mRxxxxx = String.Format("R{0:D5}", RunNum)
                    Exit Sub
                End If
            Catch ex As Exception
                RunNum = 0
            End Try
        Next

    End Sub

    Public ReadOnly Property AssignedNCIFlag As Boolean
        Get
            If mAssignedNCIUser Is Nothing Then ScanUser()
            Return mAssignedNCIFlag
        End Get
    End Property

    Private Sub ScanUser()

        Dim attribute = DivaXmlDoc.Descendants("NCI").Attributes().SingleOrDefault(Function(xa) String.Equals(xa.Name.LocalName, "User", StringComparison.InvariantCultureIgnoreCase))

        'Dim nci = (From item In DivaXmlDoc.Descendants("NCI").Attributes("user") Select item).ToList
        If attribute Is Nothing Then
            mAssignedNCIFlag = False
            mAssignedNCIUser = ""
        Else
            mAssignedNCIFlag = True
            mAssignedNCIUser = attribute.Value
        End If

    End Sub

    Public ReadOnly Property NciUser() As String
        Get
            If mAssignedNCIUser Is Nothing Then ScanUser()
            Return mAssignedNCIUser
        End Get
    End Property

    Private mValidDivaXml As Boolean = False
    Public ReadOnly Property ValidDivaXml() As Boolean
        Get
            Return mValidDivaXml
        End Get
    End Property

    Private mYear = Nothing
    Public ReadOnly Property Year() As String
        Get
            If mYear Is Nothing Then
                mYear = Format(NormExperDate, "yyyy")
            End If
            Return mYear
        End Get
    End Property

    Private mYYYYMMDD = Nothing
    Public ReadOnly Property YYYYMMDD() As String
        Get
            If mYYYYMMDD Is Nothing Then
                mYYYYMMDD = Format(NormExperDate, "yyyyMMdd")
            End If
            Return mYYYYMMDD
        End Get
    End Property

    Private mSerialNumber = Nothing
    Public ReadOnly Property SerialNumber() As String
        Get
            If mSerialNumber Is Nothing Then
                Try
                    mSerialNumber = "X"
                    Dim sn = (From cytometer In DivaXmlDoc.Descendants("data_instrument_serial_number")
                              Select cytometer).First
                    If sn IsNot Nothing Then mSerialNumber = sn.Value
                Catch ex As Exception
                    mValidDivaXml = False
                End Try
            End If
            Return mSerialNumber
        End Get
    End Property

    Private mXMLExperDate = Nothing
    Public ReadOnly Property XMLExperDate As DateTime
        Get
            If mXMLExperDate Is Nothing Then ScanDates()
            Return mXMLExperDate
        End Get
    End Property

    Private mUniqueName As String
    Public ReadOnly Property UniqueName() As String
        Get
            Dim dat = Format(NormExperDate, "yyyy-MMM-dd")
            Dim tim = Format(NormExperDate, "HH-mm")
            mUniqueName = String.Format("{0}_{1}_{2}_{3}_{4}", SerialNumber, dat, tim, NciUser, Rxxxxx).Replace(" ", "_")
            Return mUniqueName
        End Get
    End Property


    Private mExperElement As XElement
    Public ReadOnly Property ExperElement() As XElement
        Get
            mExperElement =
                    New XElement("Experiment",
                                      New XElement("Timestamp", New XAttribute("modified", DateTime.Now)),
                                      New XElement("Date", XMLExperDate),
                                      New XElement("Unique", UniqueName),
                                      New XElement("DivaXML", DivaXmlSpec),
                                      New XElement("NciUser", NciUser),
                                      New XElement("ExperUser", ExperName),
                                      New XElement("Run", Rxxxxx),
                                      New XElement("Machine", SerialNumber))
            Return mExperElement
        End Get
    End Property


    Private Sub ScanDates()

        mXMLExperDate = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss")
        mNormExperDate = Now()
        Dim dates = (From cytometer In DivaXmlDoc.Descendants("date") Select cytometer).First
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
        End If

    End Sub

    Private mNormExperDate = Nothing
    Public ReadOnly Property NormExperDate As DateTime
        Get
            If mNormExperDate Is Nothing Then ScanDates()
            Return mNormExperDate
        End Get
    End Property
    Private mExperName = Nothing
    Public ReadOnly Property ExperName As String
        Get
            If mExperName Is Nothing Then
                mExperName = Environment.GetEnvironmentVariable("Username")
                Dim names = (From cytometer In DivaXmlDoc.Descendants("experiment").Attributes("name")
              Select cytometer).First
                If names IsNot Nothing Then
                    mExperName = names.Value
                End If
            End If
            Return mExperName
        End Get
    End Property

    Private mAssignedNCIUser = Nothing
    Private mAssignedNCIFlag As Boolean = False

    Private mDivaXmlDoc = Nothing
    Public ReadOnly Property DivaXmlDoc() As XDocument
        Get
            If mDivaXmlDoc Is Nothing Then
                Try
                    mDivaXmlDoc = XDocument.Load(DivaXmlSpec)
                Catch ex As Exception
                    mDivaXmlDoc =
                        New XDocument(
                            New XDeclaration("1.0", "utf-8", "yes"), New XElement("bdfacs", ""))
                End Try
            End If
            Return mDivaXmlDoc
        End Get
    End Property

    Private mDivaPath As String
    Public ReadOnly Property DivaPath() As String
        Get
            Return mDivaPath
        End Get
    End Property

End Class
