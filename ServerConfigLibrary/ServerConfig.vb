' Author: Donald G. Plugge
' Date: 2/12/09
' Class: NIH Network specific information
Imports System.Management
'Imports System.Web.Security
Imports System.Security.Principal

Public Class ServerConfig

    Public Class ShareInfo

        Private mServer As String
        Public ReadOnly Property Server() As String
            Get
                Return mServer
            End Get
        End Property

        Public Sub New(server As String)

            mServer = server
            mShareName = Nothing
            mSharePath = Nothing

        End Sub

        Private mShareName = Nothing
        Public ReadOnly Property ShareNames() As ArrayList
            Get
                If mShareName Is Nothing Then GetSharePaths()
                Return mShareName
            End Get
        End Property

        Private mSharePath = Nothing
        Public ReadOnly Property SharePaths() As ArrayList
            Get
                If mSharePath Is Nothing Then GetSharePaths()
                Return mSharePath
            End Get
        End Property

        ' dgp rev 9/13/2010
        Private Sub GetSharePaths()

            mSharePath = New ArrayList
            mShareName = New ArrayList

            Dim query As ManagementObjectSearcher
            Dim queryCollection As ManagementObjectCollection

            Dim query_command As String = "SELECT * FROM Win32_Share"

            Dim msc As ManagementScope = New ManagementScope("\\" & Server.ToString & _
             "\root\cimv2")

            Dim select_query As SelectQuery = New SelectQuery(query_command)

            query = New ManagementObjectSearcher(msc, select_query)
            queryCollection = query.Get()

            Dim management_object As ManagementObject
            Dim name
            For Each management_object In queryCollection
                name = management_object("Name")
                If Not name.ToString.EndsWith("$") Then
                    mShareName.Add(name)
                    mSharePath.Add(management_object("Path"))
                End If
            Next management_object

        End Sub

    End Class

    Private mXMLDatabaseDoc = Nothing
    Private mXMLDatabaseEle = Nothing
    Private ReadOnly Property XMLDatabaseEle As XElement
        Get
            mXMLDatabaseEle = New XElement("Experiments", From info In WriteDatabaseDoc.Descendants("Experiment") _
            Select info)
            Return mXMLDatabaseEle
        End Get
    End Property

    Private Shared ReadOnly Property CheckPointList As String
        Get
            Return "CheckPointList"
        End Get
    End Property

    Private Shared ReadOnly Property CheckPoint As String
        Get
            Return "CheckPoint"
        End Get
    End Property

    Private Shared ReadOnly Property ServerAttribute As String
        Get
            Return "Server"
        End Get
    End Property

    Private Shared ReadOnly Property ShareAttribute As String
        Get
            Return "Share"
        End Get
    End Property

    Private Shared ReadOnly Property FCSRuns As String
        Get
            Return "FCSRuns"
        End Get
    End Property

    Private Shared ReadOnly Property Experiment As String
        Get
            Return "Experiment"
        End Get
    End Property

    Private Shared ReadOnly Property Configuration As String
        Get
            Return "Configuration"
        End Get
    End Property

    Private Shared ReadOnly Property PrimaryUpload As String
        Get
            Return "PrimaryUpload"
        End Get
    End Property

    Private Shared ReadOnly Property BackupUpload As String
        Get
            Return "BackupUpload"
        End Get
    End Property

    Private mExperElement As XElement = Nothing
    Private UniqueName = "George"

    Private mCheckSumList As Hashtable
    Private ReadOnly Property CheckSumList As hashtable
        Get
            mCheckSumList = New Hashtable
            mCheckSumList.Add("NCI-01855598.nih.gov", "Experiments")
            Return mCheckSumList
        End Get
    End Property
    Private mMessage As String



    Public Sub RemoveExperimentCheckpoint(server As String, share As String)

        Dim Reports = (From item In ReadOnlyInfo.ExperimentElement.Descendants(CheckPointList) Select item).ToList

        If Not Reports.Count = 0 Then
            Dim matches = (From item In ReadOnlyInfo.ExperimentElement.Descendants(CheckPoint) Select item).ToList
            Dim found = False
            For Each ele In matches
                If ele.Attributes(ServerAttribute)(0).Value = server And ele.Attributes(ShareAttribute)(0).Value = share Then
                    ele.Remove()
                    SaveWork()
                    Exit Sub
                End If
            Next
        End If

    End Sub

    Public Sub RemoveFCSRunsCheckpoint(server As String, share As String)

        ' Find current setting
        Dim node = CheckPointList
        Dim one = CheckPoint

        Dim Reports = (From item In ReadOnlyInfo.FCSRunsElement.Descendants(node) Select item).ToList

        If Not Reports.Count = 0 Then
            Dim matches = (From item In ReadOnlyInfo.FCSRunsElement.Descendants(one) Select item).ToList
            Dim found = False
            For Each ele In matches
                If ele.Attributes(ServerAttribute)(0).Value = server And ele.Attributes(ShareAttribute)(0).Value = share Then
                    ele.Remove()
                    SaveWork()
                    Exit Sub
                End If
            Next
        End If

    End Sub


    Public Sub FCSRunsPrimaryUpload(server As String, share As String)

        ' Find current setting
        Dim node = CheckPointList
        Dim one = CheckPoint

        Dim Reports = (From item In WriteDatabaseDoc.Element(Configuration).Element(FCSRuns).Descendants(node) Select item).ToList

        If Reports.Count = 0 Then
            WriteDatabaseDoc.Element(Configuration).Element(FCSRuns).Add(New XElement(node, New XElement(one, New XAttribute(ServerAttribute, server), New XAttribute(ShareAttribute, share))))
        Else
            Dim matches = (From item In WriteDatabaseDoc.Element(Configuration).Element(FCSRuns).Descendants(one) Select item).ToList
            Dim found = False
            For Each ele In matches
                If ele.Attributes(ServerAttribute)(0).Value = server And ele.Attributes(ShareAttribute)(0).Value = share Then Exit Sub
            Next
            WriteDatabaseDoc.Element(Configuration).Element(FCSRuns).Element(node).Add(New XElement(one, New XAttribute(ServerAttribute, server), New XAttribute(ShareAttribute, share)))
        End If
        SaveWork()

    End Sub

    Public Sub AppendExperimentCheckpoint(server As String, share As String)

        ' Find current setting
        Dim node = CheckPointList
        Dim one = CheckPoint

        Dim Reports = (From item In ReadOnlyInfo.ExperimentElement.Descendants(node) Select item).ToList

        If Reports.Count = 0 Then
            ReadOnlyInfo.ExperimentElement.Add(New XElement(node, New XElement(one, New XAttribute(ServerAttribute, server), New XAttribute(ShareAttribute, share))))
        Else
            Dim matches = (From item In ReadOnlyInfo.ExperimentElement.Descendants(one) Select item).ToList
            Dim found = False
            For Each ele In matches
                If ele.Attributes(ServerAttribute)(0).Value = server And ele.Attributes(ShareAttribute)(0).Value = share Then Exit Sub
            Next
            ReadOnlyInfo.ExperimentElement.Element(node).Add(New XElement(one, New XAttribute(ServerAttribute, server), New XAttribute(ShareAttribute, share)))
        End If
        SaveWork()

    End Sub

    Public Sub AppendFCSRunsCheckpoint(server As String, share As String)

        ' Find current setting
        Dim node = CheckPointList
        Dim one = CheckPoint

        Dim Reports = (From item In ReadOnlyInfo.FCSRunsElement.Descendants(node) Select item).ToList

        If Reports.Count = 0 Then
            ReadOnlyInfo.FCSRunsElement.Add(New XElement(node, New XElement(one, New XAttribute(ServerAttribute, server), New XAttribute(ShareAttribute, share))))
        Else
            Dim matches = (From item In ReadOnlyInfo.FCSRunsElement.Descendants(one) Select item).ToList
            Dim found = False
            For Each ele In matches
                If ele.Attributes(ServerAttribute)(0).Value = server And ele.Attributes(ShareAttribute)(0).Value = share Then Exit Sub
            Next
            ReadOnlyInfo.FCSRunsElement.Element(node).Add(New XElement(one, New XAttribute(ServerAttribute, server), New XAttribute(ShareAttribute, share)))
        End If
        SaveWork()

    End Sub

    Public Sub SaveExperimentPrimary(server As String, share As String)

        Dim Reports = (From item In ReadOnlyInfo.ExperimentElement.Descendants(PrimaryUpload) Select item).ToList

        If Reports.Count = 0 Then
            WriteDatabaseDoc.Element(Configuration).Add(New XElement(PrimaryUpload, New XAttribute(ServerAttribute, server), New XAttribute(ShareAttribute, share)))
        Else
            Reports.Item(0).Attributes(ServerAttribute)(0).Value = server
            Reports.Item(0).Attributes(ShareAttribute)(0).Value = share
        End If
        SaveWork()

    End Sub

    Public Sub SaveExperimentBackup(server As String, share As String)

        Dim Reports = (From item In ReadOnlyInfo.ExperimentElement.Descendants(BackupUpload) Select item).ToList

        If Reports.Count = 0 Then
            WriteDatabaseDoc.Element(Configuration).Add(New XElement(BackupUpload, New XAttribute(ServerAttribute, server), New XAttribute(ShareAttribute, share)))
        Else
            Reports.Item(0).Attributes(ServerAttribute)(0).Value = server
            Reports.Item(0).Attributes(ShareAttribute)(0).Value = share
        End If
        SaveWork()

    End Sub



    Public Sub SaveBackupUpload(server As String, share As String)

        ' Find current setting
        Dim node = "BackupUpload"

        Dim Reports = (From item In WriteDatabaseDoc.Descendants(node) Select item).ToList

        If Reports.Count = 0 Then
            WriteDatabaseDoc.Element(Configuration).Add(New XElement(node, New XAttribute(ServerAttribute, server), New XAttribute(ShareAttribute, share)))
        Else
            Reports.Item(0).Attributes(ServerAttribute)(0).Value = server
            Reports.Item(0).Attributes(ShareAttribute)(0).Value = share
        End If
        SaveWork()

    End Sub

    Private Sub SaveWork()

        Try
            WriteDatabaseDoc.Save(ReadOnlyInfoClass.RemoteDatabase)
            mReadonlyInfo = Nothing
        Catch ex As Exception

        End Try

    End Sub

    Public Sub FCSRunsPrimaryUploadSave(server As String, share As String)

        ' Find current setting
        Dim node = PrimaryUpload

        Dim Reports = (From item In ReadOnlyInfo.FCSRunsElement.Descendants(node) Select item).ToList

        If Reports.Count = 0 Then
            ReadOnlyInfo.FCSRunsElement.Add(New XElement(node, New XAttribute(ServerAttribute, server), New XAttribute(ShareAttribute, share)))
        Else
            Reports.Item(0).Attributes(ServerAttribute)(0).Value = server
            Reports.Item(0).Attributes(ShareAttribute)(0).Value = share
        End If
        SaveWork()

    End Sub

    Private mWriteDatabaseDoc = Nothing
    Public Property WriteDatabaseDoc() As XDocument
        Get
            If mWriteDatabaseDoc Is Nothing Then mWriteDatabaseDoc = ReadOnlyInfo.ReadonlyDatabaseDoc
            Return mWriteDatabaseDoc
        End Get
        Set(ByVal value As XDocument)
            mWriteDatabaseDoc = value
        End Set
    End Property

    Public ReadOnly Property ServerShares(server As String) As ShareInfo
        Get
            Return New ShareInfo(server)
        End Get
    End Property

    Private mReadonlyInfo = Nothing
    Public ReadOnly Property ReadOnlyInfo() As ReadOnlyInfoClass
        Get
            If mReadonlyInfo Is Nothing Then mReadonlyInfo = New ReadOnlyInfoClass
            Return mReadonlyInfo
        End Get
    End Property

    Public Class ReadOnlyInfoClass

        Private mFCSRunsCheckPointServers = Nothing
        Public ReadOnly Property FCSRunsCheckPointServers As ArrayList
            Get
                If mFCSRunsCheckPointServers Is Nothing Then ScanFCSRunsCheckPoints()
                Return mFCSRunsCheckPointServers
            End Get
        End Property

        Private mFCSRunsCheckPointShares = Nothing
        Public ReadOnly Property FCSRunsCheckPointShares As ArrayList
            Get
                If mFCSRunsCheckPointShares Is Nothing Then ScanFCSRunsCheckPoints()
                Return mFCSRunsCheckPointShares
            End Get
        End Property

        Private Sub ScanFCSRunsCheckPoints()

            mFCSRunsCheckPointServers = New ArrayList
            mFCSRunsCheckPointShares = New ArrayList

            If Not FCSRunsElement.Element(CheckPointList) Is Nothing Then
                For Each item In FCSRunsElement.Element(CheckPointList).Elements(CheckPoint)
                    For Each att In item.Attributes
                        Try
                            If att.Name.LocalName.ToLower = "server" Then mFCSRunsCheckPointServers.add(att.Value)
                            If att.Name.LocalName.ToLower = "share" Then mFCSRunsCheckPointShares.add(att.Value)
                        Catch ex As Exception

                        End Try
                    Next
                Next
            End If

        End Sub

        Private mExperCheckPointServers = Nothing
        Public ReadOnly Property ExperCheckPointServers As ArrayList
            Get
                If mExperCheckPointServers Is Nothing Then ScanExperCheckPoints()
                Return mExperCheckPointServers
            End Get
        End Property

        Private mExperCheckPointShares = Nothing
        Public ReadOnly Property ExperCheckPointShares As ArrayList
            Get
                If mExperCheckPointShares Is Nothing Then ScanExperCheckPoints()
                Return mExperCheckPointShares
            End Get
        End Property

        Private Sub ScanExperCheckPoints()

            mExperCheckPointServers = New ArrayList
            mExperCheckPointShares = New ArrayList

            If Not ExperimentElement.Element(CheckPointList) Is Nothing Then
                For Each item In ExperimentElement.Element(CheckPointList).Elements(CheckPoint)
                    For Each att In item.Attributes
                        Try
                            If att.Name.LocalName.ToLower = "server" Then mExperCheckPointServers.add(att.Value)
                            If att.Name.LocalName.ToLower = "share" Then mExperCheckPointShares.add(att.Value)
                        Catch ex As Exception

                        End Try
                    Next
                Next
            End If

        End Sub

        Public Sub ExtractFCSRunsPrimary()

            ' Find current setting
            Dim node = PrimaryUpload

            Dim Reports = (From item In FCSRunsElement.Elements(node) Select item).ToList

            If Not Reports.Count = 0 Then
                mFCSRunsPrimaryUploadServer = Reports.Item(0).Attributes(ServerAttribute)(0).Value
                mFCSRunsPrimaryUploadShare = Reports.Item(0).Attributes(ServerConfig.ShareAttribute)(0).Value
            End If

        End Sub

        Public Sub ExtractExperimentsPrimary()

            ' Find current setting
            Dim node = PrimaryUpload

            Dim Reports = (From item In ExperimentElement.Elements(node) Select item).ToList

            If Not Reports.Count = 0 Then
                mExperimentPrimaryUploadServer = Reports.Item(0).Attributes(ServerAttribute)(0).Value
                mExperimentPrimaryUploadShare = Reports.Item(0).Attributes(ShareAttribute)(0).Value
            End If

        End Sub

        Public Sub ExtractExperimentBackup()

            Dim Reports = (From item In ExperimentElement.Descendants(BackupUpload) Select item).ToList

            If Not Reports.Count = 0 Then
                mExperimentBackupServer = Reports.Item(0).Attributes(ServerAttribute)(0).Value
                mExperimentBackupShare = Reports.Item(0).Attributes(ShareAttribute)(0).Value
            End If

        End Sub

        Public Sub ExtractFCSRunsBackup()

            Dim Reports = (From item In FCSRunsElement.Descendants(BackupUpload) Select item).ToList

            If Not Reports.Count = 0 Then
                mFCSRunsBackupServer = Reports.Item(0).Attributes(ServerAttribute)(0).Value
                mFCSRunsBackupShare = Reports.Item(0).Attributes(ShareAttribute)(0).Value
            End If

        End Sub

        Private mFCSRunsBackupServer As String
        Public ReadOnly Property FCSRunsBackupServer() As String
            Get
                ExtractFCSRunsBackup()
                Return mFCSRunsBackupServer
            End Get
        End Property

        Private mFCSRunsBackupShare As String
        Public ReadOnly Property FCSRunsBackupShare() As String
            Get
                ExtractFCSRunsBackup()
                Return mFCSRunsBackupShare
            End Get
        End Property

        Private mExperimentPrimaryUploadServer As String
        Public ReadOnly Property ExperimentPrimaryUploadServer() As String
            Get
                ExtractExperimentsPrimary()
                Return mExperimentPrimaryUploadServer
            End Get
        End Property

        Private mExperimentBackupServer = Nothing
        Public ReadOnly Property ExperimentBackupServer() As String
            Get
                If mExperimentBackupServer Is Nothing Then ExtractExperimentBackup()
                Return mExperimentBackupServer
            End Get
        End Property

        Private mExperimentPrimaryUploadShare As String
        Public ReadOnly Property ExperimentPrimaryUploadShare() As String
            Get
                ExtractExperimentsPrimary()
                Return mExperimentPrimaryUploadShare
            End Get
        End Property

        Private mExperimentBackupShare = Nothing
        Public ReadOnly Property ExperimentBackupShare() As String
            Get
                If mExperimentBackupShare Is Nothing Then ExtractFCSRunsBackup()
                Return mExperimentBackupShare
            End Get
        End Property


        Private mFCSRunsPrimaryUploadServer As String
        Public ReadOnly Property FCSRunsPrimaryUploadServer() As String
            Get
                ExtractFCSRunsPrimary()
                Return mFCSRunsPrimaryUploadServer
            End Get
        End Property

        Private mFCSRunsPrimaryUploadShare As String
        Public ReadOnly Property FCSRunsPrimaryUploadShare() As String
            Get
                ExtractFCSRunsPrimary()
                Return mFCSRunsPrimaryUploadShare
            End Get
        End Property

        ' dgp rev 6/1/2011
        Public Shared ReadOnly Property RemoteDatabase() As String
            Get
                Return "\\NCI-01855598.nih.gov\Database\Test3.xml"
            End Get
        End Property

        Private Shared mMessage As String
        Private Shared mExperElement = Nothing
        Private Shared ReadOnly Property ExperElement As XElement
            Get
                Try
                    mExperElement =
                        New XElement(Configuration,
                                          New XElement("Timestamp", New XAttribute("modified", DateTime.Now))
                                        )

                Catch ex As Exception
                    mMessage = ex.Message
                    mExperElement =
                        New XElement(Configuration,
                                          New XElement("Timestamp", New XAttribute("modified", DateTime.Now)),
                                          New XElement("Error", ex.Message))
                End Try

                Return mExperElement
            End Get
        End Property

        Private mReadonlyDatabaseDoc = Nothing
        Public ReadOnly Property ReadonlyDatabaseDoc As XDocument
            Get
                If mReadonlyDatabaseDoc Is Nothing Then
                    If System.IO.File.Exists(RemoteDatabase()) Then
                        mReadonlyDatabaseDoc = XDocument.Load(RemoteDatabase())
                    Else
                        mReadonlyDatabaseDoc =
                    New XDocument(
                        New XDeclaration("1.0", "utf-8", "yes"), ExperElement)
                    End If
                End If
                Return mReadonlyDatabaseDoc
            End Get
        End Property

        Public ReadOnly Property ConfigElement() As XElement
            Get
                If ReadonlyDatabaseDoc.Element(Configuration) Is Nothing Then
                    ReadonlyDatabaseDoc.Add(New XElement(Configuration))
                End If
                Return ReadonlyDatabaseDoc.Element(Configuration)
            End Get
        End Property

        Private mFCSRunsElement = Nothing
        Public ReadOnly Property FCSRunsElement() As XElement
            Get
                If ReadonlyDatabaseDoc.Element(Configuration).Element(FCSRuns) Is Nothing Then
                    ConfigElement.Add(New XElement(FCSRuns))
                End If
                Return ConfigElement.Element(FCSRuns)
            End Get
        End Property

        Private mExperimentElement = Nothing
        Public ReadOnly Property ExperimentElement() As XElement
            Get
                If ReadonlyDatabaseDoc.Element(Configuration).Element(Experiment) Is Nothing Then
                    ConfigElement.Add(New XElement(Experiment))
                End If
                Return ConfigElement.Element(Experiment)
            End Get
        End Property

        Private mFCSRunsPrimary = Nothing
        Public ReadOnly Property FCSRunsPrimary() As String
            Get
                If mFCSRunsPrimary Is Nothing Then

                End If
                Return mFCSRunsPrimary
            End Get
        End Property

    End Class

End Class
