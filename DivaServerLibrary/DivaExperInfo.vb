Imports DivaLibrary

Public Class DivaExperInfo

    Private mExperPathExists = Nothing
    Public ReadOnly Property ExperPathExists() As Boolean
        Get
            If mExperPathExists Is Nothing Then mExperPathExists = System.IO.Directory.Exists(ExperPath)
            Return mExperPathExists
        End Get
    End Property

    Private mExperPath As String
    Public ReadOnly Property ExperPath() As String
        Get
            Return mExperPath
        End Get
    End Property

    Public Sub New(path As String)

        mExperPath = path

    End Sub

    Private mDivaExperXDoc = Nothing
    Public ReadOnly Property DivaExperXDoc() As XDocument
        Get
            If mDivaExperXDoc Is Nothing Then
                If DivaXmlFileValid Then
                    mDivaExperXDoc = XDocument.Load(DivaXmlFile)
                End If
            End If
            Return mDivaExperXDoc
        End Get
    End Property

    ' dgp rev 12/14/2011 
    Private Function ExtractInfo(ByVal item As XElement) As Hashtable

        ExtractInfo = New Hashtable
        Dim flag = False

        Dim queryssn = From n In item.Elements("specimen").Elements("tube").Elements("data_instrument_serial_number") Select n
        Try
            For Each r In queryssn
                ExtractInfo.Add("Machine", r.Value)
                flag = True
                Exit For
            Next

            If Not flag Then
                Dim query1 = From n In item.Descendants("keywords").Elements.Attributes("name") Where n.Value = "SERIAL NUMBER" Select n.Parent
                For Each r In query1
                    ExtractInfo.Add("Machine", r.Element("value").Value)
                    Exit For
                Next
            End If

        Catch ex As Exception

        End Try

        Try
            Dim query2 = From n In item.Attributes("name") Select n
            For Each r In query2
                ExtractInfo.Add("User", r.Value)
                Exit For
            Next

        Catch ex As Exception

        End Try


        Try
            Dim query3 = From n In item.Descendants("date") Select n
            For Each r In query3
                ExtractInfo.Add("DateString", Format(Convert.ToDateTime((r.Value)), "MMM-dd-yyyy"))
                ExtractInfo.Add("Date", Format(Convert.ToDateTime((r.Value)), "yyyyMMdd"))
                ExtractInfo.Add("Time", Format(Convert.ToDateTime((r.Value)), "hh:mm:ss"))
                ExtractInfo.Add("Year", Format(Convert.ToDateTime((r.Value)), "yyyy"))
                Exit For
            Next

        Catch ex As Exception

        End Try

        Try
            Dim query4 = From n In item.Descendants("specimen").Attributes("name") Select n
            For Each r In query4
                ExtractInfo.Add("Run", r.Value)
                Exit For
            Next
        Catch ex As Exception

        End Try


    End Function

    Private mFcsAndXmlFlag = Nothing
    Public ReadOnly Property FcsAndXmlFlag() As Boolean
        Get
            If mFcsAndXmlFlag Is Nothing Then
                mFcsAndXmlFlag = False
                If ExperPathExists Then
                    If (System.IO.Directory.GetFiles(ExperPath, "*.xml").Count > 0) Then
                        mFcsAndXmlFlag = System.IO.Directory.GetFiles(ExperPath, "*.fcs").Count > 0
                    End If
                End If
            End If
            Return mFcsAndXmlFlag
        End Get
    End Property

    Private mDivaXmlFile As String = ""
    Public ReadOnly Property DivaXmlFile() As String
        Get
            Return mDivaXmlFile
        End Get
    End Property

    Private mXmlError As String
    Public ReadOnly Property XmlError() As String
        Get
            Return mXmlError
        End Get
    End Property

    Private mDivaXmlFileExists = Nothing
    Public ReadOnly Property DivaXmlFileValid() As Boolean
        Get
            If mDivaXmlFileExists Is Nothing Then
                mDivaXmlFileExists = False
                If FcsAndXmlFlag Then
                    Dim test = New System.Xml.XmlDocument
                    Dim node As System.Xml.XmlNodeList
                    For Each spec In System.IO.Directory.GetFiles(ExperPath, "*.xml")
                        Try
                            test.Load(spec)
                            node = test.SelectNodes("bdfacs")
                            If (node.Count > 0) Then
                                mDivaXmlFile = spec
                                mDivaXmlFileExists = True
                            End If
                        Catch ex As Exception
                            mXmlError = ex.Message
                        End Try
                    Next
                End If
            End If
            Return mDivaXmlFileExists
        End Get
    End Property

    Private mDivaXmlExperimentList = Nothing
    Public ReadOnly Property DivaXmlExperimentList() As Hashtable
        Get
            If mDivaXmlExperimentList Is Nothing Then
                mDivaXmlExperimentList = New Hashtable
                If DivaXmlFileValid Then
                    Try

                        Dim q = From ident In DivaExperXDoc.Elements("bdfacs") From curexper In ident.Elements("experiment") Select curexper
                        If q.Count > 0 Then
                            For Each item In q
                                If item.HasAttributes Then
                                    Dim name = item.Attributes.ToArray(0).Value
                                    If Not mDivaXmlExperimentList.Contains(name) Then mDivaXmlExperimentList.Add(name, ExtractInfo(item))
                                End If
                            Next
                        Else
                            mXmlError = "No valid experiments"
                        End If
                    Catch ex As Exception

                    End Try
                End If
            End If
            Return mDivaXmlExperimentList
        End Get
    End Property

End Class
