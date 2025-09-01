Imports DivaLibrary

Public Class frmRestorevb

    ' dgp rev 10/19/2011 Restore
    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    ' dgp rev 8/24/2011 
    Private Sub ReflectArchived()

        Dim mCurArchive = ""
        If DivaScan.CurExper IsNot Nothing Then mCurArchive = DivaScan.CurExper.LocalPath

        Dim pos = 0
        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectArchived))
        Else
            lstArchived.Items.Clear()
            If DivaExper.ArchivesExists Then
                For Each item In System.IO.Directory.GetFiles(DivaExperTracker.LocalLogPath)
                    lstArchived.Items.Add(System.IO.Path.GetFileNameWithoutExtension(item))
                    If mCurArchive = item Then pos = lstArchived.Items.Count - 1
                Next
            Else
                lstArchived.Items.Add("Nothing Archived")
            End If
            lstArchived.SelectedIndex = pos
        End If

    End Sub

    ' dgp rev 8/24/2011 
    Private Sub lstArchived_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

        If Not DivaExper.ArchivesExists Then Return
        If DivaScan.CurArchive = lstArchived.SelectedItem Then Return
        DivaScan.CurArchive = lstArchived.SelectedItem

    End Sub

    ' dgp rev 10/19/2011 Restore
    Private Sub ReflectRestoreEvent()

        lblStatus.Text = mRestoreFile
        lblStatus.Refresh()

    End Sub

    Private mRestoreFile As String
    ' dgp rev 10/19/2011 Restore
    Private Sub RestoreEvent(ByVal File As String)

        mRestoreFile = File
        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectRestoreEvent))
        Else
            ReflectRestoreEvent()
        End If

    End Sub


    Private mOriginal
    Private mServerPath

    ' dgp rev 9/26/2011
    Private Sub Restore()

        mOriginal = DivaExperTracker.OriginalArchivedPath(DivaScan.CurArchive)
        mServerPath = DivaExperTracker.ServerArchivedPath(DivaScan.CurArchive)

        If System.IO.Directory.Exists(mOriginal) Then
            MsgBox(String.Format("{0} already exists", mOriginal), MsgBoxStyle.Information)
        Else
            AddHandler DivaExperTracker.RestoreDone, AddressOf RestoreDone
            AddHandler DivaExperTracker.RestoreEvent, AddressOf RestoreEvent
            DivaExperTracker.RestoreLauncher(DivaScan.CurArchive)
        End If

    End Sub

    Private Sub ReflectArchivedExper()

    End Sub

    Private Sub ReflectRestoreDone(ByVal flag As Boolean)

    End Sub

    ' dgp rev 9/8/2010 
    Private Sub RestoreDone(ByVal Count As Short)

        ReflectRestoreDone(Count > 0)

    End Sub


    ' dgp rev 9/26/2011 
    Private Sub RestoreDone(ByVal flag As Boolean)

        If flag Then
            DivaScan.CurExper = New DivaExper(mOriginal)
            If Not DivaScan.ArchivedExperList.Contains(mOriginal) Then DivaScan.ArchivedExperList.Add(mOriginal)
            ReflectArchivedExper()
            MsgBox(String.Format("{0} Restored", mOriginal), MsgBoxStyle.Information)
        Else
            MsgBox("Restore Error", MsgBoxStyle.Information)
        End If

    End Sub

    ' dgp rev 10/19/2011 Restore
    Private Sub frmRestorevb_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If DivaScan.CurExper.ArchiveStatus Then
            If Not DivaScan.ArchivedList.Contains(DivaScan.CurExper.UniqueName) Then DivaScan.ArchivedList.Add(DivaScan.CurExper.UniqueName)
            ReflectArchived()
        End If

    End Sub

    ' dgp rev 10/19/2011 Restore
    Private Sub cmdRestore_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdRestore.Click

        Restore()

    End Sub
End Class