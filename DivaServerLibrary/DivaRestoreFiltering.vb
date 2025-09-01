Imports DivaLibrary

Public Class DivaRestoreFiltering

    Private mLocalOverviewList = Nothing
    Public ReadOnly Property LocalOverviewList() As ArrayList
        Get
            If mLocalOverviewList Is Nothing Then
                mLocalOverviewList = New ArrayList
                Dim root = System.IO.Path.Combine(FCS_Classes.FlowStructure.FlowRoot, "Shares")
                If System.IO.Directory.Exists(root) Then
                    For Each server In System.IO.Directory.GetDirectories(root)
                        For Each share In System.IO.Directory.GetDirectories(server)
                            If System.IO.File.Exists(System.IO.Path.Combine(share, DivaConstaints.DivaOverviewXmlFilename)) Then mLocalOverviewList.add(share)
                        Next
                    Next
                End If
            End If
            Return mLocalOverviewList
        End Get
    End Property

    Public Sub ClearLocalOverviewList()

        mLocalOverviewList = Nothing

    End Sub

    Public ReadOnly Property FirstTimeFlag() As Boolean
        Get
            Return Not System.IO.Directory.Exists(System.IO.Path.Combine(FCS_Classes.FlowStructure.FlowRoot, "Shares"))
        End Get
    End Property

    Private mAllDocs As XDocument
    Public ReadOnly Property AllDocs As XDocument
        Get
            If mAllDocs Is Nothing Then
                If Not LocalOverviewList.Count = 0 Then
                    mAllDocs = XDocument.Load(System.IO.Path.Combine(LocalOverviewList(0), DivaConstaints.DivaOverviewXmlFilename))
                    For idx = 0 To LocalOverviewList.Count - 1
                        Try
                            Dim path = LocalOverviewList(idx)
                            mAllDocs.Root.Add(XDocument.Load(System.IO.Path.Combine(path, DivaConstaints.DivaOverviewXmlFilename)).Root.Elements())
                        Catch ex As Exception

                        End Try
                    Next
                End If
            End If
            Return mAllDocs
        End Get
    End Property


    ' dgp rev 12/14/2011 
    Private mFullList = Nothing
    Public ReadOnly Property FullList As ArrayList
        Get
            If mFullList Is Nothing Then
                Dim tree = New XElement("Experiments", From info In AllDocs.Descendants("Experiment") _
                Select info)
                Dim tmp = (From info In tree.Elements _
                                Select info.<User>.Value, info.<Run>.Value, MyDate = info.<Date>.Value, info.<Machine>.Value _
                                Order By MyDate).ToArray
                mFullList = New ArrayList
                For Each item In tmp
                    mFullList.add(item)
                Next
            End If
            Return mFullList
        End Get
    End Property

    ' dgp rev 12/14/2011 
    Private mFullRunList = Nothing
    Public ReadOnly Property FullRunList As ArrayList
        Get
            If mFullRunList Is Nothing Then
                mFullRunList = New ArrayList
                For Each item In FullList
                    mFullRunList.add(item.Run)
                Next
            End If
            Return mFullRunList
        End Get
    End Property

    ' dgp rev 12/14/2011 
    Private mFullDateList = Nothing
    Public ReadOnly Property FullDateList As ArrayList
        Get
            If mFullDateList Is Nothing Then
                mFullDateList = New ArrayList
                For Each item In FullList
                    mFullDateList.add(item.MyDate)
                Next
            End If
            Return mFullDateList
        End Get
    End Property

    ' dgp rev 12/14/2011 
    Private mFullMachineList = Nothing
    Public ReadOnly Property FullMachineList As ArrayList
        Get
            If mFullMachineList Is Nothing Then
                mFullMachineList = New ArrayList
                For Each item In FullList
                    mFullMachineList.add(item.Machine)
                Next
            End If
            Return mFullMachineList
        End Get
    End Property


    ' dgp rev 12/14/2011 
    Private mFullUserList = Nothing
    Public ReadOnly Property FullUserList As ArrayList
        Get
            If mFullUserList Is Nothing Then
                mFullUserList = New ArrayList
                For Each item In FullList
                    mFullUserList.add(item.User)
                Next
            End If
            Return mFullUserList
        End Get
    End Property

    ' dgp rev 12/14/2011 
    Private mUniqueUserList = Nothing
    Public ReadOnly Property UniqueUserList As ArrayList
        Get
            If mUniqueUserList Is Nothing Then
                Dim tree = New XElement("Experiments", From info In AllDocs.Descendants("Experiment") _
                Select info)
                Dim tmp = (From info In tree.Elements _
                                Select info.<User>.Value _
                                Distinct).ToArray
                mUniqueUserList = New ArrayList
                For Each item In tmp
                    mUniqueUserList.add(item)
                Next
            End If
            Return mUniqueUserList
        End Get
    End Property

    ' dgp rev 12/14/2011 
    Private mUniqueMachineList = Nothing
    Public ReadOnly Property UniqueMachineList As ArrayList
        Get
            If mUniqueMachineList Is Nothing Then
                Dim tree = New XElement("Experiments", From info In AllDocs.Descendants("Experiment") _
                Select info)
                Dim tmp = (From info In tree.Elements _
                                Select info.<Machine>.Value _
                                Distinct).ToArray
                mUniqueMachineList = New ArrayList
                For Each item In tmp
                    mUniqueMachineList.add(item)
                Next
            End If
            Return mUniqueMachineList
        End Get
    End Property

    Private mSearchUser As String
    Public Property SearchUser() As String
        Get
            Return mSearchUser
        End Get
        Set(ByVal value As String)
            mSearchUser = value
        End Set
    End Property

    Private mSearchRun As String
    Public Property SearchRun() As String
        Get
            Return mSearchRun
        End Get
        Set(ByVal value As String)
            mSearchRun = value
        End Set
    End Property

    Private mSearchDate As String
    Public Property SearchDate() As String
        Get
            Return mSearchDate
        End Get
        Set(ByVal value As String)
            mSearchDate = value
        End Set
    End Property

    Private mSearchMatch As String
    Public ReadOnly Property SearchMatch() As String
        Get
            Dim tree = New XElement("Experiments", From info In AllDocs.Descendants("Experiment") Select info)
            Dim tmp = (From info In tree.Elements _
                            Select info Where info.<Run>.Value = SearchRun And info.<User>.Value = SearchUser).ToArray
            For Each item In tmp
                mSearchMatch = System.IO.Path.GetDirectoryName(item.Attribute("path").Value)
            Next
            Return mSearchMatch
        End Get
    End Property

    ' dgp rev 12/14/2011 
    Private mUniqueRunList = Nothing
    Public ReadOnly Property UniqueRunList As ArrayList
        Get
            If mUniqueRunList Is Nothing Then
                Dim tree = New XElement("Experiments", From info In AllDocs.Descendants("Experiment") _
                Select info)
                Dim tmp = (From info In tree.Elements _
                                Select info.<Run>.Value _
                                Distinct).ToArray
                mUniqueRunList = New ArrayList
                For Each item In tmp
                    mUniqueRunList.add(item)
                Next
            End If
            Return mUniqueRunList
        End Get
    End Property

    ' dgp rev 12/14/2011 
    Private mUniqueDateList = Nothing
    Public ReadOnly Property UniqueDateList As ArrayList
        Get
            If mUniqueDateList Is Nothing Then
                Dim tree = New XElement("Experiments", From info In AllDocs.Descendants("Experiment") _
                Select info)
                Dim tmp = (From info In tree.Elements _
                                Select info.<Date>.Value _
                                Distinct).ToArray
                mUniqueDateList = New ArrayList
                For Each item In tmp
                    mUniqueDateList.add(item)
                Next
            End If
            Return mUniqueDateList
        End Get
    End Property


End Class
