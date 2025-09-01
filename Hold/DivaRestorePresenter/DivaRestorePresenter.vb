Imports DivaLibrary
Imports HelperClasses

Public Class DivaRestorePresenter

    Private mDivaRestoreView = Nothing
    Public ReadOnly Property DivaRestoreView() As DivaRestoreView.DivaRestoreView
        Get
            If mDivaRestoreView Is Nothing Then mDivaRestoreView = New DivaRestoreView.DivaRestoreView
            Return mDivaRestoreView
        End Get
    End Property

    Public Sub OpenForm()

        DivaRestoreView.CurrentYear = Now.Year
        DivaRestoreView.YearsList = DivaRestoreModel.DivaRestoreConstaints.YearsList
        AddHandler DivaRestoreView.LoadEvent, AddressOf DivaRestoreViewLoadEventHandler
        DivaRestoreView.OpenForm()

    End Sub

    Private Sub DivaRestoreViewLoadEventHandler()

        DivaRestoreView.Form.ReflectYears

    End Sub

End Class
