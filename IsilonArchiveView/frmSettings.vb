Imports System.Windows.Forms
Imports System.Drawing

Public Class frmSettings

    Private mSettingsView As SettingsView
    Public Property SettingsView As SettingsView
        Get
            Return mSettingsView
        End Get
        Set(value As SettingsView)
            mSettingsView = value
        End Set
    End Property

    Public Sub New(view As SettingsView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mSettingsView = view

    End Sub

    ' dgp rev 11/1/2011
    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Public Sub ReflectRoot()

        txtRoot.Text = SettingsView.CurrentDivaSourceRoot

    End Sub

    Public Sub ReflectInfo()

        SettingsView.SaveEnabled = False
        lblSN.Text = SettingsView.SerialNumber
        txtNewName.Text = SettingsView.CytName

    End Sub

    Private mCurrentPath As String

    Private mCurName As String

    Private Sub frmName_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        SettingsView.TriggerLoadEvent()

    End Sub


    ' dgp rev 1/11/2012
    Private Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click

        SettingsView.CytName = txtNewName.Text
        SettingsView.TriggerSaveEvent()

    End Sub

    Public Sub ReflectSave()

        cmdSave.Enabled = (Not txtNewName.Text = mCurName)

    End Sub

    Private Sub txtNewName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtNewName.TextChanged

        ReflectSave()

    End Sub

    Public Sub ReflectLogs()

        Dim item
        Dim pos = 0
        lstLogFiles.Items.Clear()
        If SettingsView.LogFiles.Count = 0 Then
            lstLogFiles.Items.Add("No Log Files Found")
        Else
            For Each item In SettingsView.LogFiles
                lstLogFiles.Items.Add(item)
                If SettingsView.CurrentPath = item Then pos = lstLogFiles.Items.Count - 1
            Next
        End If
        lstLogFiles.SelectedIndex = pos
        lstLogFiles.Refresh()

    End Sub

    ' dgp rev 11/21/2011 View the current log file
    Private Sub cmdViewLog_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdViewLog.Click

        'dgp        Process.Start(String.Format("notepad"), DivaLibrary.DivaLogger.FilePath)

    End Sub

    Public Sub ReflectArchiveList()

        lstUploadPoints.Items.Clear()
        For Each item In SettingsView.DivaArchiveLocationList
            lstUploadPoints.Items.Add(item)
        Next

    End Sub

    Public Sub ReflectArchiveFree()

        lstFree.Items.Clear()
        For Each item In SettingsView.DivaArchiveLocationFree
            lstFree.Items.Add(item)
        Next

    End Sub

    Private Sub lstUploadPoints_DragDrop(sender As Object, e As System.Windows.Forms.DragEventArgs) Handles lstUploadPoints.DragDrop

        Dim point = lstUploadPoints.PointToClient(New System.Drawing.Point(e.X, e.Y))
        Dim pos = lstUploadPoints.IndexFromPoint(point)
        If (pos < 0) Then pos = lstUploadPoints.Items.Count - 1
        Dim tmp1 = New ArrayList
        Dim tmp2 = New ArrayList
        Dim val1 = lstUploadPoints.SelectedItem
        Dim selidx = lstUploadPoints.SelectedIndex
        Dim val2 = SettingsView.DivaArchiveLocationFree(selidx)
        For idx = 0 To SettingsView.DivaArchiveLocationList.Count - 1
            If idx = pos Then
                tmp1.Add(val1)
                tmp2.Add(val2)
            End If
            If Not idx = selidx Then
                tmp1.Add(SettingsView.DivaArchiveLocationList(idx))
                tmp2.Add(SettingsView.DivaArchiveLocationFree(idx))
            End If
        Next
        SettingsView.DivaArchiveLocationList = tmp1
        SettingsView.DivaArchiveLocationFree = tmp2
        ReflectArchiveList()
        ReflectArchiveFree()

    End Sub

    Private Sub lstUploadPoints_DragOver(sender As Object, e As System.Windows.Forms.DragEventArgs) Handles lstUploadPoints.DragOver

        e.Effect = DragDropEffects.Move

    End Sub

    Private Sub lstUploadPoints_DrawItem(sender As Object, e As System.Windows.Forms.DrawItemEventArgs) Handles lstUploadPoints.DrawItem

        Try
            If lstUploadPoints.Items(e.Index).ToString() = SettingsView.CurrentDivaArchiveRoot Then
                e.Graphics.FillRectangle(Brushes.LightGreen, e.Bounds)
            End If
            e.Graphics.DrawString(lstUploadPoints.Items(e.Index).ToString(), e.Font, Brushes.Black, New System.Drawing.PointF(e.Bounds.X, e.Bounds.Y))
            e.DrawFocusRectangle()
        Catch ex As Exception

        End Try

    End Sub

    Private Sub lstUploadPoints_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles lstUploadPoints.MouseDown

        If lstUploadPoints.SelectedItem Is Nothing Then Exit Sub
        lstUploadPoints.DoDragDrop(lstUploadPoints.SelectedItem, DragDropEffects.Move)

    End Sub

    Private Sub cmdSaveOrder_Click(sender As System.Object, e As System.EventArgs) Handles cmdSaveOrder.Click

        SettingsView.TriggerSaveOrderEvent()

    End Sub

    Sub ReflectMinimum()

        txtMinimum.Text = SettingsView.ShareMinimum

    End Sub

    Private Sub txtMinimum_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtMinimum.TextChanged

        SettingsView.ShareMinimum = txtMinimum.Text

    End Sub

    Public Sub ReflectLocalRoot()

        txtRoot.Text = SettingsView.CurrentDivaSourceRoot

    End Sub

    Private Sub cmdBrowse_Click(sender As System.Object, e As System.EventArgs) Handles cmdBrowse.Click

        fbdSourceRoot.SelectedPath = SettingsView.CurrentDivaSourceRoot
        If fbdSourceRoot.ShowDialog = Windows.Forms.DialogResult.OK Then
            SettingsView.CurrentDivaSourceRoot = fbdSourceRoot.SelectedPath
            SettingsView.TriggerChangeLocalRootEvent()
        End If


    End Sub

End Class