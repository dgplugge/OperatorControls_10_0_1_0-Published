Public Class frmTestRestore

    Private mDivaExperConfig As DivaExperConfigModel.DivaExperConfig
    Public Property DivaExperConfig() As DivaExperConfigModel.DivaExperConfig
        Get
            Return mDivaExperConfig
        End Get
        Set(ByVal value As DivaExperConfigModel.DivaExperConfig)
            mDivaExperConfig = value
        End Set
    End Property

    Private mDivaExperListConfig As DivaExperConfigModel.DivaExperListConfig
    Public Property DivaExperListConfig() As DivaExperConfigModel.DivaExperListConfig
        Get
            Return mDivaExperListConfig
        End Get
        Set(ByVal value As DivaExperConfigModel.DivaExperListConfig)
            mDivaExperListConfig = value
        End Set
    End Property

    Private mYearList As List(Of String)
    Private Sub frmTestRestore_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim yr = 2007
        ComboBox1.Items.Clear()

        For idx = 0 To 13
            ComboBox1.Items.Add(yr.ToString)
            yr += 1
        Next
        ComboBox1.SelectedIndex = ComboBox1.Items.Count - 1

    End Sub

    Private mDivaExperDates As DivaRestoreModel.DivaRestoreDates
    Public Property DivaExperDates() As DivaRestoreModel.DivaRestoreDates
        Get
            Return mDivaExperDates
        End Get
        Set(ByVal value As DivaRestoreModel.DivaRestoreDates)
            mDivaExperDates = value
        End Set
    End Property

    Private mDivaExperYear As DivaRestoreModel.DivaRestoreYear
    Public Property DivaExperYear() As DivaRestoreModel.DivaRestoreYear
        Get
            Return mDivaExperYear
        End Get
        Set(ByVal value As DivaRestoreModel.DivaRestoreYear)
            mDivaExperYear = value
        End Set
    End Property
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        ListBox1.Items.Clear()

        DivaExperYear = New DivaRestoreModel.DivaRestoreYear(mCurrentYear)
        AddHandler DivaExperYear.ScanYearEvent, AddressOf DivaExperYearScanYearEventHandler
        AddHandler DivaExperYear.ScanEvent, AddressOf DivaExperYearScanEventHandler
        AddHandler DivaExperYear.ScanYearDoneEvent, AddressOf DivaExperYearScanYearDoneEventHandler
        DivaExperYear.LaunchScanYear()

    End Sub

    Private Sub DivaExperYearScanEventHandler(status As String)

        mScanEventInfo = status
        ReflectScanEvent()

    End Sub
    Private Sub DivaExperDatesScanEventHandler(status As String)

        mScanEventInfo = status
        ReflectScanDatesEvent()

    End Sub

    Private Sub DivaExperDatesScanDatesDoneEventHandler(cnt As Integer)

        mScanEventInfo = String.Format("{0} date paths found", cnt)

        ReflectRestoreUniqueDatesList()

    End Sub
    Private Sub DivaExperYearScanYearDoneEventHandler(cnt As Integer)

        mScanEventInfo = String.Format("{0} year paths found", cnt)
        ReflectScanEvent()

    End Sub

    Public Sub ReflectScanEvent()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectScanEvent))
        Else
            TextBox1.Text = mScanEventInfo
        End If


    End Sub

    Public Sub ReflectScanDatesEvent()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectScanDatesEvent))
        Else
            ListBox2.Items.Add(System.IO.Path.GetFileNameWithoutExtension(mScanEventYearInfo))
        End If

    End Sub
    Public Sub ReflectScanYearEvent()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectScanYearEvent))
        Else
            ListBox1.Items.Add(mScanEventYearInfo)
        End If


    End Sub

    Private mScanEventInfo As String
    Private mScanEventYearInfo As String
    Private Sub DivaExperYearScanYearEventHandler(status As String)

        mScanEventYearInfo = status
        ReflectScanYearEvent()

    End Sub
    Private Sub DivaExperDatesScanDatesEventHandler(status As String)

        mScanEventYearInfo = status
        ReflectScanDatesEvent()

    End Sub

    Public Sub ReflectRestoreList()

        ListBox1.Items.Clear()
        If DivaExperYear.DivaRestoreByYearPathList IsNot Nothing Then
            For Each Item In DivaExperYear.DivaRestoreByYearPathList
                ListBox1.Items.Add(Item)
            Next
        End If

    End Sub

    Public Sub ReflectRestoreDatesList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectRestoreDatesList))
        Else
            ListBox2.Items.Clear()
            If DivaExperDates.DivaRestoreDatePathList IsNot Nothing Then
                For Each Item In DivaExperDates.DivaRestoreDatePathList
                    ListBox2.Items.Add(System.IO.Path.GetFileNameWithoutExtension(Item))
                Next
            End If
        End If

    End Sub

    Public Sub ReflectRestoreUniqueDatesList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectRestoreUniqueDatesList))
        Else
            ListBox2.Items.Clear()
            If DivaExperDates.UniqueDates IsNot Nothing Then
                If DivaExperDates.UniqueDates IsNot Nothing Then
                    For Each Item In DivaExperDates.UniqueDates
                        ListBox2.Items.Add(Item)
                    Next
                End If
            End If
        End If

    End Sub



    Private mCurrentYear As String
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged

        ListBox2.Items.Clear()
        ListBox3.Items.Clear()
        ListBox4.Items.Clear()
        ListBox5.Items.Clear()

        mCurrentYear = ComboBox1.SelectedItem
        DivaExperYear = New DivaRestoreModel.DivaRestoreYear(mCurrentYear)
        ReflectRestoreList()

        DivaExperDates = New DivaRestoreModel.DivaRestoreDates(mCurrentYear)
        ReflectRestoreUniqueDatesList()

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        ListBox2.Items.Clear()

        DivaExperDates = New DivaRestoreModel.DivaRestoreDates(mCurrentYear)
        AddHandler DivaExperDates.ScanEvent, AddressOf DivaExperDatesScanDatesEventHandler
        AddHandler DivaExperDates.ScanDateEvent, AddressOf DivaExperDatesScanEventHandler
        AddHandler DivaExperDates.ScanDatesDoneEvent, AddressOf DivaExperDatesScanDatesDoneEventHandler
        DivaExperDates.LaunchScanDates()

    End Sub

    Private mCurrentDate As String

    Private mDivaRestoreUsers As DivaRestoreModel.DivaRestoreUsers
    Public Property DivaRestoreUsers() As DivaRestoreModel.DivaRestoreUsers
        Get
            Return mDivaRestoreUsers
        End Get
        Set(ByVal value As DivaRestoreModel.DivaRestoreUsers)
            mDivaRestoreUsers = value
        End Set
    End Property

    Public Sub ReflectUniqueUsers()

        ListBox3.Items.Clear()
        For Each item In DivaRestoreUsers.UniqueDisplayUsers
            ListBox3.Items.Add(item)
        Next

    End Sub
    Private Sub ListBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListBox2.SelectedIndexChanged

        mCurrentDate = ListBox2.SelectedItem
        DivaRestoreUsers = New DivaRestoreModel.DivaRestoreUsers(mCurrentYear)
        DivaRestoreUsers.SetDate(mCurrentDate)
        ReflectUniqueUsers()

    End Sub

    Private mDivaRestoreRuns As DivaRestoreModel.DivaRestoreRuns
    Public Property DivaRestoreRuns() As DivaRestoreModel.DivaRestoreRuns
        Get
            Return mDivaRestoreRuns
        End Get
        Set(ByVal value As DivaRestoreModel.DivaRestoreRuns)
            mDivaRestoreRuns = value
        End Set
    End Property

    Private mCurrentUser As String

    Public Sub ReflectUniqueRuns()

        ListBox4.Items.Clear()
        For Each item In DivaRestoreRuns.RunInfoList
            ListBox4.Items.Add(item.RunName)
        Next


    End Sub

    Private Sub ListBox3_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListBox3.SelectedIndexChanged

        mCurrentUser = ListBox3.SelectedItem
        DivaRestoreRuns = New DivaRestoreModel.DivaRestoreRuns(mCurrentYear)
        DivaRestoreRuns.SetDate(mCurrentDate)
        DivaRestoreRuns.SetUser(mCurrentUser)
        ReflectUniqueRuns()

    End Sub

    Private mDivaExperInfo As DivaServerLibrary.DivaExperInfo
    Public Property DivaExperInfo() As DivaServerLibrary.DivaExperInfo
        Get
            Return mDivaExperInfo
        End Get
        Set(ByVal value As DivaServerLibrary.DivaExperInfo)
            mDivaExperInfo = value
        End Set
    End Property

    Public Sub ReflectInfoHash()

        ListBox5.Items.Clear()
        Dim de As DictionaryEntry
        For Each de In DivaInfoHash
            ListBox5.Items.Add(de.Value)
        Next

    End Sub

    Private DivaInfoHash As Hashtable
    Private Sub ReflectExperInfo()

        DivaExperInfo = New DivaServerLibrary.DivaExperInfo(DivaRestoreRuns.CurrentRunPath)
        If Not DivaExperInfo.DivaXmlExperimentList.Count = 0 Then
            DivaInfoHash = DivaExperInfo.DivaXmlExperimentList(DivaExperInfo.DivaXmlExperimentList.Keys(0))
            ReflectInfoHash()
        Else
            MsgBox(DivaExperInfo.XmlError, MsgBoxStyle.Information)
        End If

    End Sub

    Private mCurrentRun As String
    Private Sub ListBox4_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListBox4.SelectedIndexChanged

        mCurrentRun = ListBox4.SelectedItem
        DivaRestoreRuns.SetRun(mCurrentRun)
        ReflectExperInfo()

    End Sub

End Class
