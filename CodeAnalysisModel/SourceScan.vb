Imports System.IO
Imports System.Net.Mime.MediaTypeNames
Imports System.Text.RegularExpressions
Imports CodeAnalysisDatabase
Public Class SourceScan

    Private mSourceSpec As String
    Public Property SourceSpec() As String
        Get
            Return mSourceSpec
        End Get
        Set(ByVal value As String)
            mSourceSpec = value
        End Set
    End Property

    Private mScanThread As Threading.Thread
    Public ReadOnly Property ScanThread() As Threading.Thread
        Get
            Return mScanThread
        End Get
    End Property

    Public Event ScanSourceDoneEvent()
    Public Event ScanSourceEvent(path As String)

    Public Sub LaunchSourceScan()

        mScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ScanSourceThread))
        mScanThread.Name = "StartBackup"

        mScanThread.Start()

    End Sub

    Private mSourceInfoList = Nothing
    Public ReadOnly Property SourceInfoList() As List(Of SourceInfo)
        Get
            Return mSourceInfoList
        End Get
    End Property

    Public Sub AssignSources(lst As List(Of SourceInfo))

        mSourceInfoList = lst

    End Sub

    Private Sub ScanSourceThread()

        mSourceInfoList = New List(Of SourceInfo)

        SurroundingSub(SourceSpec)

        RaiseEvent ScanSourceDoneEvent()

    End Sub

    Private mDivaXmlDoc = Nothing
    Public ReadOnly Property DivaXmlDoc() As XDocument
        Get
            If mDivaXmlDoc Is Nothing Then
                Try
                    mDivaXmlDoc = XDocument.Load(SourceSpec)
                Catch ex As Exception
                    mDivaXmlDoc =
                        New XDocument(
                            New XDeclaration("1.0", "utf-8", "yes"), New XElement("bdfacs", ""))
                End Try
            End If
            Return mDivaXmlDoc
        End Get
    End Property

    Private Sub SurroundingSub(ProjFile As String)

        mSourceInfoList = New List(Of SourceInfo)
        RaiseEvent ScanSourceEvent(ProjFile)

        '        Dim mDivaXMLLinqDoc = XDocument.Load(ProjFile)
        Dim Sources = New List(Of String)
        Try

            Dim root As XElement = XElement.Load(SourceSpec)
            Dim address As IEnumerable(Of XElement) = (From el In root.Elements("Project") Select el).ToList

            For Each item In root.Elements
                If item.Name.ToString.ToLower.Contains("itemgroup") Then
                    For Each subitem In item.Elements.ToList
                        If subitem.Name.ToString.ToLower.Contains("compile") Then
                            For Each att In subitem.Attributes.ToList
                                If att.Name.ToString.ToLower.Contains("include") Then
                                    Dim info5 = att
                                    If Not att.Value.ToLower.Contains("designer") And Not att.Value.ToLower.Contains("assemblyinfo") Then
                                        Sources.Add(att.Value)
                                    End If
                                End If
                            Next
                        End If
                    Next
                End If
            Next

        Catch ex As Exception

        End Try



        'Dim Content = File.ReadAllText(ProjFile)
        'Dim projReg As Regex = New Regex("ProjectReference\(""\{[\w-]*\}""\) = ""([\w _]*.*)"", ""(.*\.(cs|fs|vcx|vb)proj)""", RegexOptions.Compiled)
        'Dim matches = projReg.Matches(Content).Cast(Of Match)()
        'Dim Sources = matches.[Select](Function(x) x.Groups(2).Value).ToList()

        For i As Integer = 0 To Sources.Count - 1
            If Not Path.IsPathRooted(Sources(i)) Then Sources(i) = Path.Combine(Path.GetDirectoryName(SourceSpec), Sources(i))
            Sources(i) = Path.GetFullPath(Sources(i))
            Dim ProjSpec = Path.GetFullPath(Sources(i))
            mSourceInfoList.Add(New SourceInfo(ProjSpec))
            RaiseEvent ScanSourceEvent(ProjFile)
        Next
    End Sub

    ' xyzzy
    Private Sub SurroundingSubX(ProjFile As String)

        mSourceInfoList = New List(Of SourceInfo)
        RaiseEvent ScanSourceEvent(ProjFile)

        Dim Content = File.ReadAllText(ProjFile)
        Dim projReg As Regex = New Regex("ProjectReference\(""\{[\w-]*\}""\) = ""([\w _]*.*)"", ""(.*\.(cs|fs|vcx|vb)proj)""", RegexOptions.Compiled)
        Dim matches = projReg.Matches(Content).Cast(Of Match)()
        Dim Sources = matches.[Select](Function(x) x.Groups(2).Value).ToList()

        For i As Integer = 0 To Sources.Count - 1
            If Not Path.IsPathRooted(Sources(i)) Then Sources(i) = Path.Combine(Path.GetDirectoryName(ProjFile), Sources(i))
            Sources(i) = Path.GetFullPath(Sources(i))
            Dim ProjSpec = Path.GetFullPath(Sources(i))
            mSourceInfoList.Add(New SourceInfo(ProjSpec))
            RaiseEvent ScanSourceEvent(ProjFile)
        Next
    End Sub

    Public Sub New(root As String)

        mSourceSpec = root

        ScanSourceThread()

    End Sub

End Class
