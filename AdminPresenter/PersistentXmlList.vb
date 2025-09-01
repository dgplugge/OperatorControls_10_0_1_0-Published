Imports System.Xml.Linq

Public Class PersistentXmlList

    Public Sub New(filespec As String)

        mXmlPath = System.IO.Path.GetDirectoryName(filespec)
        mUniqueName = System.IO.Path.GetFileNameWithoutExtension(filespec)
        If System.IO.File.Exists(filespec) Then LoadList()

    End Sub

    Private mElapsedHours = Nothing
    Public ReadOnly Property ElapsedHours() As Double
        Get
            If mElapsedHours Is Nothing Then
                mElapsedHours = -1
                If System.IO.File.Exists(XmlSpec) Then
                    Dim XMLDoc = XDocument.Load(XmlSpec)
                    For Each item In XMLDoc.Descendants("Timestamp").Attributes("modified")
                        Dim info = item.Value
                        mElapsedHours = Now.Subtract(info).Hours + (Now.Subtract(info).Minutes / 60.0)
                        Exit For
                    Next
                End If
            End If
            Return mElapsedHours
        End Get
    End Property

    Private Sub LoadList()

        mPathList = New List(Of String)
        'If ElapsedHours < 2.0 Then
        Dim XMLDoc = XDocument.Load(XmlSpec)
            Dim tmp = (From c In XMLDoc.Descendants("Paths") From path In c.Elements("Path") Select path.Value).ToArray
            If Not tmp.Count = 0 Then
                Array.Sort(tmp)
                For Each item In tmp
                    If Not item.Length = 0 Then mPathList.Add(item)
                Next
            End If
        'End If

    End Sub

    Private mRoot As String
    Public ReadOnly Property Root() As String
        Get
            Return mRoot
        End Get
    End Property

    Private mPathList As New List(Of String)
    Public ReadOnly Property PathList() As List(Of String)
        Get
            Return mPathList
        End Get
    End Property

    Private mMessage As String
    Public ReadOnly Property Message() As String
        Get
            Return mMessage
        End Get
    End Property

    Private mUniqueName As String = "Default"
    Public Property UniqueName() As String
        Get
            Return mUniqueName
        End Get
        Set(ByVal value As String)
            mUniqueName = value
        End Set
    End Property

    ' dgp rev 3/6/2012
    Private mXmlSpec = Nothing
    Public ReadOnly Property XmlSpec As String
        Get
            If mXmlSpec Is Nothing Then
                mXmlSpec = System.IO.Path.Combine(XmlPath, String.Format("{0}.xml", UniqueName))
            End If
            Return mXmlSpec
        End Get
    End Property

    ' dgp rev 3/6/2012
    Private mXmlPath = Nothing
    Public ReadOnly Property XmlPath As String
        Get
            If mXmlPath Is Nothing Then
                mXmlPath = System.Environment.GetEnvironmentVariable("APPDATA")
                mXmlPath = System.IO.Path.Combine(mXmlPath, "Utilities")
            End If
            Return mXmlPath
        End Get
    End Property

    Public Sub Save()

        Try
            If HelperClasses.Utility.Create_Tree(XmlPath) Then ExperElement.Save(XmlSpec)
        Catch ex As Exception
            mMessage = ex.Message
        End Try

    End Sub

    Private mExperElement As XElement
    Public ReadOnly Property ExperElement As XElement
        Get
            Try
                mExperElement =
                    New XElement("VbFiles",
                                      New XElement("Timestamp", New XAttribute("modified", DateTime.Now)),
                                      New XElement("Root", Root),
                                      New XElement("Paths",
                                        From sc In PathList
                                        Select
                                            ne = New XElement("Path", sc)
                                    )
                                )

            Catch ex As Exception
                mMessage = ex.Message
                mExperElement =
                    New XElement("Experiment",
                                      New XElement("Timestamp", New XAttribute("modified", DateTime.Now)),
                                      New XElement("Error", ex.Message))
            End Try

            Return mExperElement
        End Get
    End Property

    Public Sub SetList(arrayList As List(Of String))

        mPathList = arrayList

    End Sub


End Class
