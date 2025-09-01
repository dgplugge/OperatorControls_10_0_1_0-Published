Imports Microsoft.VisualBasic.Devices

Public Class SolutionsDetails

    Private mSolutionsInfoList As List(Of SolutionInfo)
    Public ReadOnly Property SolutionsInfoList() As List(Of SolutionInfo)
        Get
            If mSolutionsInfoList Is Nothing Then
                mSolutionsInfoList = (From row In CodeAnalysisTableAdapter.GetData Order By row.SolutionModDate Descending
                                      Select New SolutionInfo(row.SolutionName, row.SolutionPath,
                                          row.SolutionModDate, row.SolutionSpec, row.SolutionCount)).ToList
            End If
            Return mSolutionsInfoList
        End Get
    End Property

    Private mNewSolutionsInfoList As List(Of SolutionInfo)
    Public ReadOnly Property NewSolutionsInfoList() As List(Of SolutionInfo)
        Get
            Return mNewSolutionsInfoList
        End Get
    End Property

    Public Sub NewlyScannedInfo(lst As List(Of SolutionInfo))

        mNewSolutionsInfoList = lst

    End Sub

    Public Sub New()



    End Sub

    'Public Sub New(lst As List(Of SolutionInfo))

    '    mNewSolutionsInfoList = lst

    'End Sub

    Private mCodeAnalysisTableAdapter As CodeAnalysisDataSetTableAdapters.CodeAnalysisTableAdapter
    Public ReadOnly Property CodeAnalysisTableAdapter() As CodeAnalysisDataSetTableAdapters.CodeAnalysisTableAdapter
        Get
            If mCodeAnalysisTableAdapter Is Nothing Then mCodeAnalysisTableAdapter = New CodeAnalysisDataSetTableAdapters.CodeAnalysisTableAdapter
            Return mCodeAnalysisTableAdapter
        End Get
    End Property

    Private mMissingRecordsList = Nothing
    Public ReadOnly Property MissingRecordsList() As List(Of SolutionInfo)
        Get
            If mMissingRecordsList Is Nothing Then
                mMissingRecordsList = NewSolutionsInfoList.Where(
                    Function(p) Not CodeAnalysisTableAdapter.GetData.Any(
                    Function(p2) p2.SolutionPath.Trim = p.SolutionPath.Trim)).ToList
            End If
            Return mMissingRecordsList
        End Get
    End Property

    Public Sub SolutionRecordBaseInfo()

        For Each item In MissingRecordsList
            Try
                CodeAnalysisTableAdapter.InsertQueryBaseInfo(item.SolutionPath, item.SolutionLastWrite, item.SolutionSpec, item.SolutionName, item.SolutionCount)
            Catch ex As Exception

            End Try
        Next

    End Sub

End Class
