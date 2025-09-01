Imports DivaLibrary

Public Class frmScan

    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    ' dgp rev 9/7/2011 
    Private Sub txtRoot_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

        If System.IO.Directory.Exists(txtRoot.Text) Then
            DivaScan.DivaRoot = txtRoot.Text
            cmdScan.Enabled = True
        End If

    End Sub

    'dgp rev 8/29/2010 Reflect the new path
    Private Sub ReflectRoot()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectRoot))
        Else
            txtRoot.Text = mCurRoot
        End If

    End Sub

    Private Sub ScanDone()

        ReflectExperiments()

    End Sub

    ' dgp rev 8/31/2010 
    Private Sub ScanThread()

        spinScan.Visible = True

        DivaScan.ScanThread()

    End Sub

    ' dgp rev 8/31/2010 
    Private Sub ReflectExperiments()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectExperiments))
        Else
            spinScan.Visible = False
            lstExper.SelectedIndex = lstExper.Items.Count - 1
        End If

    End Sub

    ' dgp rev 10/28/2011
    Private Sub frmScan_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        spinScan.Visible = False
        cmdSave.Enabled = False
        mCurRoot = DivaScan.DivaRoot

        ' dgp rev 4/29/2011 
        AddHandler DivaScan.ScanDone, AddressOf ScanDone
        AddHandler DivaScan.ScanEvent, AddressOf ScanEvent

        ReflectRoot()

    End Sub

    ' dgp rev 12/1/2011 
    Private Sub ReflectScanEvent()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectScanEvent))
        Else
            lstExper.Items.Add(mNewExperFound)
            lstDates.Items.Add(DivaScan.AllValidExperList(mNewExperFound).NormalExperDate.ToString)
            lstUsers.Items.Add(DivaScan.AllValidExperList(mNewExperFound).User.ToString)
            lstRuns.Items.Add(DivaScan.AllValidExperList(mNewExperFound).Run.ToString)
            lstExper.Refresh()
            lstDates.Refresh()
            lstUsers.Refresh()
            lstRuns.Refresh()
            lstExper.SelectedIndex = lstExper.Items.Count - 1
        End If
    End Sub

    Private Sub cmdRoot_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdRoot.Click

        fbdRootPath.SelectedPath = mCurRoot
        If fbdRootPath.ShowDialog = Windows.Forms.DialogResult.OK Then
            mCurRoot = fbdRootPath.SelectedPath
            ReflectRoot()
        End If

    End Sub

    ' dgp rev 10/28/2011 Scan for experiments
    Private Sub cmdScan_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdScan.Click

        If System.IO.Directory.Exists(mCurRoot) Then
            lstExper.Items.Clear()
            DivaScan.DivaRoot = mCurRoot
            ScanThread()
        Else
            MsgBox(String.Format("Invalid path - {0}", mCurRoot))
        End If

    End Sub

    Private mNewExperFound As String
    Private Sub ScanEvent(ByVal PathSpec As String)

        mNewExperFound = PathSpec
        ReflectScanEvent()

    End Sub

    ' dgp rev 10/28/2011 Current Scan Root
    Private mCurRoot As String
    Private Sub txtRoot_TextChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtRoot.TextChanged

        cmdSave.Enabled = True
        mCurRoot = txtRoot.Text

    End Sub

    Private Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click

        DivaScan.DivaRoot = mCurRoot
        cmdSave.Enabled = False

    End Sub

    Private Sub lstRuns_Scroll(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstRuns.DisplayMemberChanged

    End Sub
End Class