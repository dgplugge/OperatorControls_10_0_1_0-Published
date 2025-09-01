Imports DivaLibrary

Public Class DivaDownloadPresenter

    Private mDivaDownloadView = Nothing
    Public Property DivaDownloadView() As DivaRestoreView.DivaDownloadView
        Get
            If mDivaDownloadView Is Nothing Then mDivaDownloadView = New DivaRestoreView.DivaDownloadView
            Return mDivaDownloadView
        End Get
        Set(ByVal value As DivaRestoreView.DivaDownloadView)
            mDivaDownloadView = value
        End Set
    End Property

    Private mSourcePath As String
    Public Property SourcePath() As String
        Get
            Return mSourcePath
        End Get
        Set(ByVal value As String)
            mSourcePath = value
        End Set
    End Property

    Public Sub OpenForm()

        AddHandler DivaDownloadView.LoadEvent, AddressOf LoadEventHandler
        AddHandler DivaDownloadView.ChangeFlagEvent, AddressOf ChangeFlagEventHandler
        AddHandler DivaDownloadView.ChangeRootEvent, AddressOf ChangeRootEventHandler
        AddHandler DivaDownloadView.DownloadEvent, AddressOf DownloadEventHandler

        DivaDownloadView.SourcePath = SourcePath
        DivaDownloadView.OpenForm()

    End Sub

    Private mCurrentExperiment As DivaLibrary.DivaExperMove
    Public Property CurrentExperiment() As DivaLibrary.DivaExperMove
        Get
            Return mCurrentExperiment
        End Get
        Set(ByVal value As DivaLibrary.DivaExperMove)
            mCurrentExperiment = value
        End Set
    End Property

    Private Sub LoadEventHandler()

        CurrentExperiment = New DivaLibrary.DivaExperMove(DivaDownloadView.SourcePath)
        AddHandler CurrentExperiment.TransferEvent, AddressOf TransferEventHandler
        AddHandler CurrentExperiment.DoneEvent, AddressOf DoneEventHandler

        DivaDownloadView.MachineFlag = CurrentExperiment.RestoreMachineFlag
        DivaDownloadView.YearFlag = CurrentExperiment.RestoreYearFlag
        DivaDownloadView.DateFlag = CurrentExperiment.RestoreDateFlag
        DivaDownloadView.UserFlag = CurrentExperiment.RestoreUserFlag
        DivaDownloadView.RunFlag = CurrentExperiment.RestoreRunFlag
        DivaDownloadView.CurrentRoot = CurrentExperiment.RestoreRoot

        DivaDownloadView.OriginalLocation = CurrentExperiment.OriginalLocation

        DivaDownloadView.SuggestedTargetPath = CurrentExperiment.RestoreRoot
        DivaDownloadView.Form.ReflectTarget()
        DivaDownloadView.Form.ReflectOriginalLocation()
        DivaDownloadView.Form.ReflectFlags()

    End Sub

    Private Sub ChangeFlagEventHandler()

        CurrentExperiment.RestoreMachineFlag = DivaDownloadView.MachineFlag
        CurrentExperiment.RestoreYearFlag = DivaDownloadView.YearFlag
        CurrentExperiment.RestoreDateFlag = DivaDownloadView.DateFlag
        CurrentExperiment.RestoreUserFlag = DivaDownloadView.UserFlag
        CurrentExperiment.RestoreRunFlag = DivaDownloadView.RunFlag
        DivaDownloadView.SuggestedTargetPath = CurrentExperiment.RestoreRoot
        If DivaDownloadView.MachineFlag Then DivaDownloadView.SuggestedTargetPath = System.IO.Path.Combine(DivaDownloadView.SuggestedTargetPath, CurrentExperiment.CurArchive.SerialNumber)
        If DivaDownloadView.YearFlag Then DivaDownloadView.SuggestedTargetPath = System.IO.Path.Combine(DivaDownloadView.SuggestedTargetPath, CurrentExperiment.CurArchive.Year)
        If DivaDownloadView.DateFlag Then DivaDownloadView.SuggestedTargetPath = System.IO.Path.Combine(DivaDownloadView.SuggestedTargetPath, CurrentExperiment.CurArchive.DateYYYYMMDD)
        If DivaDownloadView.UserFlag Then DivaDownloadView.SuggestedTargetPath = System.IO.Path.Combine(DivaDownloadView.SuggestedTargetPath, CurrentExperiment.CurArchive.User)
        If DivaDownloadView.RunFlag Then DivaDownloadView.SuggestedTargetPath = System.IO.Path.Combine(DivaDownloadView.SuggestedTargetPath, CurrentExperiment.CurArchive.Run)

        DivaDownloadView.Form.ReflectTarget()

    End Sub

    Private Sub DownloadEventHandler()

        If System.IO.Path.GetFileNameWithoutExtension(DivaDownloadView.FinalTargetPath) = CurrentExperiment.CurArchive.User Then
            CurrentExperiment.TargetSpecification = DivaDownloadView.FinalTargetPath
        Else
            CurrentExperiment.TargetSpecification = System.IO.Path.Combine(DivaDownloadView.FinalTargetPath, CurrentExperiment.CurArchive.User)
        End If
        DivaDownloadView.FileCount = System.IO.Directory.GetFiles(DivaDownloadView.SourcePath).Count
        DivaDownloadView.Form.ReflectInitRestore()
        CurrentExperiment.LaunchRestore()

    End Sub

    Private Sub ChangeRootEventHandler()

        CurrentExperiment.RestoreRoot = DivaDownloadView.CurrentRoot
        DivaDownloadView.SuggestedTargetPath = CurrentExperiment.RestoreRoot
        If DivaDownloadView.MachineFlag Then DivaDownloadView.SuggestedTargetPath = System.IO.Path.Combine(DivaDownloadView.SuggestedTargetPath, CurrentExperiment.CurArchive.SerialNumber)
        If DivaDownloadView.YearFlag Then DivaDownloadView.SuggestedTargetPath = System.IO.Path.Combine(DivaDownloadView.SuggestedTargetPath, CurrentExperiment.CurArchive.Year)
        If DivaDownloadView.DateFlag Then DivaDownloadView.SuggestedTargetPath = System.IO.Path.Combine(DivaDownloadView.SuggestedTargetPath, CurrentExperiment.CurArchive.DateYYYYMMDD)
        If DivaDownloadView.UserFlag Then DivaDownloadView.SuggestedTargetPath = System.IO.Path.Combine(DivaDownloadView.SuggestedTargetPath, CurrentExperiment.CurArchive.User)
        If DivaDownloadView.RunFlag Then DivaDownloadView.SuggestedTargetPath = System.IO.Path.Combine(DivaDownloadView.SuggestedTargetPath, CurrentExperiment.CurArchive.Run)

        DivaDownloadView.Form.ReflectTarget()

    End Sub

    Private Sub TransferEventHandler(Filename As String, Count As Integer)

        DivaDownloadView.Form.ReflectFileTransfered(Count, Filename)

    End Sub

    Private Sub DoneEventHandler(Successful As Boolean)

        DivaDownloadView.StatusMessage = CurrentExperiment.Message
        DivaDownloadView.Form.ReflectDone()

    End Sub



End Class
