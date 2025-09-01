Imports CodeAnalysisModel

Public Class CodeSearchPresenter

    Private mCodeSearchView = Nothing
    Public ReadOnly Property CodeSearchView() As CodeAnalysisView.CodeSearchView
        Get
            If mCodeSearchView Is Nothing Then mCodeSearchView = New CodeAnalysisView.CodeSearchView
            Return mCodeSearchView
        End Get
    End Property

    Public Property SourceSpecList As List(Of String)

    Public Sub OpenPresenter()

        CodeSearchView.SourceSpecList = SourceSpecList

        AddHandler CodeSearchView.LoadEvent, AddressOf CodeSearchViewLoadEventHandler
        AddHandler CodeSearchView.SearchFileEvent, AddressOf AdvancedSearchViewSearchFileEventHandler
        AddHandler CodeSearchView.ClearResultsEvent, AddressOf AdvancedSearchViewClearResultsEventHandler
        AddHandler CodeSearchView.FileSelectEvent, AddressOf AdvancedSearchViewFileSelectEventHandler

        CodeSearchView.OpenForm()


    End Sub


    Private mSearchFileInfo As SearchFileInfo
    Public Property SearchFileInfo() As SearchFileInfo
        Get
            Return mSearchFileInfo
        End Get
        Set(ByVal value As SearchFileInfo)
            mSearchFileInfo = value
        End Set
    End Property
    Private Sub AdvancedSearchViewFileSelectEventHandler()

        SearchFileInfo = New SearchFileInfo(CodeSearchView.CurrentFile)
        SearchFileInfo.Buffer = CodeSearchView.Buffer
        SearchFileInfo.SearchExpression = CodeSearchView.SearchExpression
        SearchFileInfo.RegExFlag = CodeSearchView.RegExFlag
        CodeSearchView.SurroundingText = SearchFileInfo.SurroundingText
        CodeSearchView.Form.ReflectSurroundingText

    End Sub

    Private Sub AdvancedSearchViewClearResultsEventHandler()

        AdvancedScan.ClearSearchResults()
        CodeSearchView.ResultsSearchList = AdvancedScan.CurrentSearchList
        CodeSearchView.Form.ReflectSearchResults()

    End Sub

    Private Sub CodeSearchViewLoadEventHandler()

        CodeSearchView.Form.ReflectSourceSpecList()
        CodeSearchView.Form.ReflectBuffer()

    End Sub

    Private mAdvancedScan As AdvancedSearch
    Public Property AdvancedScan() As AdvancedSearch
        Get
            Return mAdvancedScan
        End Get
        Set(value As AdvancedSearch)
            mAdvancedScan = value
        End Set
    End Property

    Private Sub AdvancedSearchViewSearchFileEventHandler()

        If mAdvancedScan Is Nothing Then mAdvancedScan = New CodeAnalysisModel.AdvancedSearch(CodeSearchView.SourceSpecList)

        AddHandler AdvancedScan.FileSearchEvent, AddressOf SearchEventHandler
        AddHandler AdvancedScan.FileSearchDoneEvent, AddressOf SearchDoneHandler
        AdvancedScan.SearchExpression = CodeSearchView.SearchExpression
        AdvancedScan.RegExFlag = CodeSearchView.RegExFlag
        AdvancedScan.LaunchFileSearch()

    End Sub

    Private Sub SearchEventHandler(file As String)

        CodeSearchView.ResultFolder = file
        CodeSearchView.Form.ReflectFileEvent()

    End Sub

    Private Sub SearchDoneHandler()

        CodeSearchView.ResultsSearchList = AdvancedScan.CurrentResultsList
        CodeSearchView.Form.ReflectSearchResults()
        CodeSearchView.Form.ReflectDone()

    End Sub

End Class
