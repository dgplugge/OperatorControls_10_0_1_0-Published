Public Class DivaRestoreConstaints

    Private Shared Sub AssignYears()

        Dim startYear = 2007
        Dim endYear = Now.Year

        mYearsList = New List(Of String)

        For idx = startYear To endYear
            mYearsList.Add(idx)
        Next

    End Sub

    Private Shared mYearsList = Nothing
    Public Shared ReadOnly Property YearsList() As List(Of String)
        Get
            If mYearsList Is Nothing Then AssignYears()
            Return mYearsList
        End Get
    End Property

    Public Sub New()



    End Sub

End Class
