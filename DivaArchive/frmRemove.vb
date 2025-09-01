Imports DivaLibrary

Public Class frmRemove

    ' dgp rev 10/19/2011 
    Private Sub RescanExperiments()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf RescanExperiments))
        Else
            cmdPurge.Enabled = False
            lstDate.Items.Clear()
            lstRuns.Items.Clear()
            lstUsers.Items.Clear()
            lstDate.SelectedIndex = -1
            lstRuns.SelectedIndex = -1
            lstUsers.SelectedIndex = -1
            lstbDates.Items.Clear()
            lstbRuns.Items.Clear()
            lstbUsers.Items.Clear()
            lstExper.Items.Clear()
            lstExper.Text = ""
            lstExper.Refresh()
            DivaScan.ReScanExperimentList()
        End If

    End Sub

    ' dgp rev 11/10/2011 
    Private Sub ReflectFilteredEvent()

        If (mArchivedIndex = 0) Then
        Else
            lstExper.Items.Add(DivaScan.ArchivedExperList(mArchivedIndex - 1))
            lstDate.Items.Add(DivaScan.AllValidExperList(DivaScan.ArchivedExperList(mArchivedIndex - 1)).NormalExperDate.ToString)
            lstUsers.Items.Add(DivaScan.AllValidExperList(DivaScan.ArchivedExperList(mArchivedIndex - 1)).User.ToString)
            lstRuns.Items.Add(DivaScan.AllValidExperList(DivaScan.ArchivedExperList(mArchivedIndex - 1)).Run.ToString)
            lstbDates.Items.Add(DivaScan.AllValidExperList(DivaScan.ArchivedExperList(mArchivedIndex - 1)).NormalExperDate.ToString)
            lstbUsers.Items.Add(DivaScan.AllValidExperList(DivaScan.ArchivedExperList(mArchivedIndex - 1)).User.ToString)
            lstbRuns.Items.Add(DivaScan.AllValidExperList(DivaScan.ArchivedExperList(mArchivedIndex - 1)).Run.ToString)
            cmdPurge.Enabled = True
            lstExper.Refresh()
            lstDate.Refresh()
            lstUsers.Refresh()
            lstRuns.Refresh()
            lstbDates.Refresh()
            lstbUsers.Refresh()
            lstbRuns.Refresh()

            lstExper.SelectedIndex = mArchivedIndex - 1

        End If

    End Sub

    Private mArchivedIndex
    ' dgp rev 11/10/2011 
    Private Sub ReflectArchivedExper(ByVal Count As Short)

        mArchivedIndex = Count
        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectFilteredEvent))
        Else
            ReflectFilteredEvent()
        End If

    End Sub

    ' dgp rev 11/10/2011 
    Private Sub frmRemove_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        AddHandler DivaScan.ArchivedExperEvent, AddressOf ReflectArchivedExper
        AddHandler DivaScan.ScanDone, AddressOf ReflectScanDone
        ScanThread()

    End Sub

    Private mExperDateList As New ArrayList
    Private mExperDateHash As New Hashtable

    ' dgp rev 11/10/2011 
    Private Sub PurgeSingle()

        If DivaScan.AllValidExperList(DivaScan.ArchivedExperList(mArchivedIndex)) IsNot Nothing Then
            If System.IO.Directory.Exists(DivaScan.AllValidExperList(DivaScan.ArchivedExperList(mArchivedIndex)).RemotePath) Then
                If MsgBox(String.Format("Delete {0}", DivaScan.AllValidExperList(DivaScan.ArchivedExperList(mArchivedIndex)).LocalPath), MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
                    System.IO.Directory.Delete(DivaScan.AllValidExperList(DivaScan.ArchivedExperList(mArchivedIndex)).LocalPath, True)
                    If DivaScan.ArchivedExperList.Contains(lstExper.SelectedItem) Then
                        DivaScan.AllValidExperList.Remove(lstExper.SelectedItem)
                    End If
                    ReflectPurgeButton()
                    RescanExperiments()
                End If
            End If
        End If

    End Sub

    ' dgp rev 9/23/2011 Reflect the Archive
    Private Sub ReflectPurgeButton()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectPurgeButton))
        Else
            If DivaScan.AllValidExperList(DivaScan.ArchivedExperList(mArchivedIndex)) Is Nothing Then
                lblUniqueName.Text = "Nothing"
                cmdPurge.Enabled = False
            Else
                If System.IO.Directory.Exists(DivaScan.AllValidExperList(DivaScan.ArchivedExperList(mArchivedIndex)).LocalPath) Then
                    lblUniqueName.Text = DivaScan.AllValidExperList(DivaScan.ArchivedExperList(mArchivedIndex)).UniqueName
                    cmdPurge.Enabled = System.IO.Directory.Exists(DivaScan.AllValidExperList(DivaScan.ArchivedExperList(mArchivedIndex)).RemotePath)
                End If
            End If
        End If

    End Sub

    ' dgp rev 11/10/2011 
    Private Sub PurgeAll()

        Dim exper
        mExperDateList = New ArrayList
        mExperDateHash = New Hashtable
        For Each exper In DivaScan.ArchivedExperList
            Dim objExper = New DivaExper(exper)
            Dim Dat = Format(Convert.ToDateTime(objExper.XMLExperDate.ToString), "yyyyMMddHHmm")
            ' dgp rev 9/26/2011 if overwrite then add to list
            ' dgp rev 9/26/2011 if not overwrite, then check for server copy
            If System.IO.Directory.Exists(objExper.CurrentFullServerUploadTarget) Then
                If Not mExperDateList.Contains(Dat) Then
                    mExperDateList.Add(Dat)
                    mExperDateHash.Add(Dat, exper)
                End If
            End If
        Next
        mExperDateList.Sort()

        For Each dat In mExperDateList
            If mExperDateHash.ContainsKey(dat) Then
                '                mExperObj = New DivaExper(mExperDateHash(dat))
                PurgeSingle()
            End If
        Next


    End Sub

    Private mPurgeAllFlag As Boolean = False
    ' dgp rev 9/14/2011 Purge experiment if archive 
    Private Sub cmdPurge_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPurge.Click

        If mPurgeAllFlag Then
            PurgeAll()
        Else
            PurgeSingle()
        End If

    End Sub

    ' dgp rev 11/10/2011 
    Private Sub lstDate_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstDate.SelectedIndexChanged

        If mArchivedIndex = lstDate.SelectedIndex Then Return
        lstExper.SelectedIndex = lstDate.SelectedIndex

    End Sub

    ' dgp rev 11/10/2011 
    Private Sub lstbDates_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstbDates.SelectedIndexChanged

        If mArchivedIndex = lstbDates.SelectedIndex Then Return
        lstExper.SelectedIndex = lstbDates.SelectedIndex
        ReflectSelection()

    End Sub

    ' dgp rev 11/10/2011 
    Private Sub lstUsers_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstUsers.SelectedIndexChanged

        If mArchivedIndex = lstUsers.SelectedIndex Then Return
        lstExper.SelectedIndex = lstUsers.SelectedIndex

    End Sub

    ' dgp rev 11/10/2011 
    Private Sub lstbUsers_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstbUsers.SelectedIndexChanged

        If mArchivedIndex = lstbUsers.SelectedIndex Then Return
        lstExper.SelectedIndex = lstbUsers.SelectedIndex
        ReflectSelection()

    End Sub

    ' dgp rev 11/10/2011 
    Private Sub lstRuns_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstRuns.SelectedIndexChanged

        If mArchivedIndex = lstRuns.SelectedIndex Then Return
        lstExper.SelectedIndex = lstRuns.SelectedIndex

    End Sub

    ' dgp rev 11/8/2011
    Private Sub ReflectSelection()

        lstbDates.SelectedIndex = mArchivedIndex
        lstbRuns.SelectedIndex = mArchivedIndex
        lstbUsers.SelectedIndex = mArchivedIndex

    End Sub

    ' dgp rev 11/10/2011 
    Private Sub lstbRuns_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstbRuns.SelectedIndexChanged

        If mArchivedIndex = lstbRuns.SelectedIndex Then Return
        lstExper.SelectedIndex = lstbRuns.SelectedIndex
        ReflectSelection()

    End Sub

    ' dgp rev 8/31/2010 
    Private Sub ScanThread()

        SpinScan.Visible = True

        DivaScan.ScanThread()

    End Sub


    ' dgp rev 10/18/2011 new experiment
    Public Sub ReflectCurExperiment()

        lstUsers.SelectedIndex = mArchivedIndex
        lstRuns.SelectedIndex = mArchivedIndex
        lstDate.SelectedIndex = mArchivedIndex
        lstDate.Refresh()
        lstUsers.Refresh()
        lstRuns.Refresh()

        lstExper.Refresh()

        If DivaScan.AllValidExperList(DivaScan.ArchivedExperList(mArchivedIndex)) Is Nothing Then
            lblUniqueName.Text = "Nothing"
        Else
            lblUniqueName.Text = DivaScan.AllValidExperList(DivaScan.ArchivedExperList(mArchivedIndex)).UniqueName
        End If

    End Sub


    ' dgp rev 11/10/2011 
    Private Sub lstExper_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstExper.SelectedIndexChanged

        If mArchivedIndex = lstExper.SelectedIndex Then Return
        mArchivedIndex = lstExper.SelectedIndex
        ReflectCurExperiment()
        ReflectPurgeButton()

    End Sub

    ' dgp rev 11/10/2011 
    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub
    ' dgp rev 11/14/2011 Scan Done
    Private Sub ReflectScanDone()

        SpinScan.Visible = False

    End Sub

    Private mCount
    ' dgp rev 11/14/2011 Scan Done
    Private Sub ReflectScanDone(ByVal Count As Short)

        mCount = Count
        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectScanDone))
        Else
            ReflectScanDone()
        End If

    End Sub

End Class