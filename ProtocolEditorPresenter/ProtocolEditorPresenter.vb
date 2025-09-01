Imports System.IO
Imports System.Drawing
Imports ProtocolEditorView

Public Class ProtocolEditorPresenter

    Private mProtocolEditorView = Nothing
    Public ReadOnly Property ProtocolEditorView() As ProtocolEditorView.ProtocolEditorView
        Get
            If mProtocolEditorView Is Nothing Then mProtocolEditorView = New ProtocolEditorView.ProtocolEditorView
            Return mProtocolEditorView
        End Get
    End Property

    Public Sub OpenPresenter()

        ' dgp 01/03/2023 get the real server list of users, not the registered users
        ' only the actual user can create his default table and path
        ' create now, if default table and path does not exist for user
        UserProtocolConfig = New FcsProtocolLibrary.FcsProtocolConfig(ActualUser, True)
        If Not UserProtocolConfig.UserPathExists Then UserProtocolConfig.CreateInitialUserPath()

        ProtocolEditorView.UserActualServerList = UserProtocolConfig.ActualUserList
        '        ProtocolEditorView.UserInfoList = (From row In FlowLabGroupLibrary.FlowLabUserDatabaseLookup.UserInfoList Order By row.Lastname).ToList

        SoftwarePackages.InstallInfo.Analytics()

        AddHandler ProtocolEditorView.LoadEvent, AddressOf ProtocolEditorViewLoadEventHandler
        AddHandler ProtocolEditorView.ImportProtocolEvent, AddressOf ProtocolEditorViewImportProtocolEventHandler
        AddHandler ProtocolEditorView.LoadProtocolEvent, AddressOf ProtocolEditorViewLoadProtocolEventHandler
        AddHandler ProtocolEditorView.SaveProtocolEvent, AddressOf ProtocolEditorViewSaveProtocolEventHandler
        AddHandler ProtocolEditorView.ResetTitleEvent, AddressOf ProtocolEditorViewResetTitleEventHandler
        AddHandler ProtocolEditorView.RestoreEvent, AddressOf ProtocolEditorViewRestoreEventHandler
        AddHandler ProtocolEditorView.UserSelectEvent, AddressOf ProtocolEditorViewUserSelectEventHandler
        AddHandler ProtocolEditorView.PrintProtocolEvent, AddressOf ProtocolEditorViewPrintProtocolEventHandler
        AddHandler ProtocolEditorView.NewProtocolEvent, AddressOf ProtocolEditorViewNewProtocolEventHandler
        AddHandler ProtocolEditorView.ExtractProtocolEvent, AddressOf ProtocolEditorViewExtractProtocolEventHandler
        AddHandler ProtocolEditorView.RunSelectionEvent, AddressOf ProtocolEditorViewRunSelectionEventHandler
        AddHandler ProtocolEditorView.EditProtocolEvent, AddressOf ProtocolEditorViewEditProtocolEventHandler
        AddHandler ProtocolEditorView.DeleteProtocolEvent, AddressOf ProtocolEditorViewDeleteProtocolEventHandler
        AddHandler EditProtocolView.SaveProtocolEvent, AddressOf EditProtocolViewSaveProtocolEventHandler

        ProtocolEditorView.CurrentUser = CurrentUser
        ProtocolEditorView.OpenForm()

    End Sub

    Private Sub ProtocolEditorViewDeleteProtocolEventHandler()

        Dim filepath = System.IO.Path.Combine(UserProtocolConfig.SelectProtocolServerPath, String.Format("{0}.xml", ProtocolEditorView.ProtocolName))
        If MsgBox(String.Format("Delete Protocol {0}", ProtocolEditorView.ProtocolName), MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
            System.IO.File.Delete(filepath)
            ProtocolEditorView.ProtocolList = UserProtocolConfig.DynProtocolList
            ProtocolEditorView.Form.ReflectProtocolList()
        End If

    End Sub

    Private Sub EditProtocolViewSaveProtocolEventHandler()

        Dim filepath = System.IO.Path.Combine(UserProtocolConfig.SelectProtocolServerPath, String.Format("{0}.xml", EditProtocolView.ProtocolName))
        ProtocolEditor = New ProtocolEditorNonMicrosoftModel.ProtocolEditorModel(EditProtocolView.ViewDataTable)
        ProtocolEditor.Save_Table(filepath)

        UserProtocolConfig = New FcsProtocolLibrary.FcsProtocolConfig(ProtocolEditorView.CurrentUser)

        ProtocolEditorView.ProtocolName = EditProtocolView.ProtocolName
        ProtocolEditorView.ProtocolList = UserProtocolConfig.DynProtocolList
        ProtocolEditorView.Form.ReflectProtocolList()

    End Sub

    Private mMasterProtocol As ProtocolEditorNonMicrosoftModel.FCSProtocol
    Public Property MasterProtocol() As ProtocolEditorNonMicrosoftModel.FCSProtocol
        Get
            Return mMasterProtocol
        End Get
        Set(ByVal value As ProtocolEditorNonMicrosoftModel.FCSProtocol)
            mMasterProtocol = value
        End Set
    End Property

    Private mEditProtocolView As ProtocolEditorView.EditProtocolView
    Public ReadOnly Property EditProtocolView() As ProtocolEditorView.EditProtocolView
        Get
            If mEditProtocolView Is Nothing Then mEditProtocolView = New ProtocolEditorView.EditProtocolView
            Return mEditProtocolView
        End Get
    End Property

    Private Sub ProtocolEditorViewEditProtocolEventHandler()

        MasterProtocol = New ProtocolEditorNonMicrosoftModel.FCSProtocol(ProtocolEditorView.FullProtocolSpec)
        '    FCS_Classes.FCSTable.User = ProtocolEditorView.CurrentUser
        MasterProtocol.ProtocolName = System.IO.Path.GetFileNameWithoutExtension(ProtocolEditorView.FullProtocolSpec)

        If (Not MasterProtocol Is Nothing) Then

            If (MasterProtocol.Valid) Then

                EditProtocolView.ViewDataTable = MasterProtocol.FCSDataTable
                EditProtocolView.ProtocolName = MasterProtocol.ProtocolName
                EditProtocolView.OpenForm()

                ProtocolEditorView.ProtocolName = EditProtocolView.ProtocolName
                ProtocolEditorView.ProtocolList = UserProtocolConfig.DynProtocolList
                ProtocolEditorView.Form.ReflectProtocolList()
                '                MasterProtocol = EditProtocolView.FCSProtocol
                Return
            End If
        End If

        'ProtocolEditorView.Form.Reflect_Table()

    End Sub

    Private Sub ProtocolEditorViewRunSelectionEventHandler()

        Try
            FullRunSpec = UserRunList.FullSpecHashTable(ProtocolEditorView.SelectedRun)
            FCSRun = New FCS_Classes.FCSRun(FullRunSpec)
            ProtocolEditorView.ValidProtocolFlag = FCSRun.FCS_Files(0) IsNot Nothing And FCSRun.FCS_Files(0).Table_Flag
        Catch ex As Exception

        End Try
        ProtocolEditorView.Form.ReflectExtractButton()

    End Sub

    Private mFullRunSpec As String
    Public Property FullRunSpec() As String
        Get
            Return mFullRunSpec
        End Get
        Set(ByVal value As String)
            mFullRunSpec = value
        End Set
    End Property

    Private mFCSRun As FCS_Classes.FCSRun
    Public Property FCSRun() As FCS_Classes.FCSRun
        Get
            Return mFCSRun
        End Get
        Set(ByVal value As FCS_Classes.FCSRun)
            mFCSRun = value
        End Set
    End Property

    Private mActualUser As String = Environment.UserName
    Public ReadOnly Property ActualUser() As String
        Get
            Return mActualUser
        End Get
    End Property

    Private mCurrentuser As String = Environment.UserName
    Public Property CurrentUser() As String
        Get
            Return mCurrentuser
        End Get
        Set(ByVal value As String)
            mCurrentuser = value
        End Set
    End Property


    Private Sub ProtocolEditorViewExtractProtocolEventHandler()

        If FCSRun.ExtractRunProtocol() Then
            Dim info = FCSRun.Protocol
        End If

    End Sub

    Private mProtocolEditor As ProtocolEditorNonMicrosoftModel.ProtocolEditorModel
    Public Property ProtocolEditor() As ProtocolEditorNonMicrosoftModel.ProtocolEditorModel
        Get
            Return mProtocolEditor
        End Get
        Set(ByVal value As ProtocolEditorNonMicrosoftModel.ProtocolEditorModel)
            mProtocolEditor = value
        End Set
    End Property

    'Private mADGroup = Nothing
    'Public ReadOnly Property ADGroup() As FlowLabGroupLibrary.ActiveDirectoryGroup
    '    Get
    '        If mADGroup Is Nothing Then
    '            mADGroup = New FlowLabGroupLibrary.ActiveDirectoryGroup
    '            '                mADGroup.UserContext = UserContext
    '        End If
    '        Return mADGroup
    '    End Get
    'End Property

    Private Sub ProtocolEditorViewLoadEventHandler()

        ProtocolEditorView.FlowLabUsers = ProtocolEditorView.UserActualServerList
        ProtocolEditorView.Form.Reflect_NCIUsers()

    End Sub

    Private CurrentDate As String = DateTime.Now.ToString("yyMMdd")

    Private Sub ProtocolEditorViewImportProtocolEventHandler()

        ProtocolEditor = New ProtocolEditorNonMicrosoftModel.ProtocolEditorModel(ProtocolEditorView.ProtocolName)

        ProtocolEditorView.ProtocolName = String.Format("{0}_{1}", ProtocolEditorView.CurrentUser, CurrentDate)
        ProtocolEditorView.Form.ReflectName()
        ProtocolEditorView.ViewDataTable = ProtocolEditor.OriginalTable
        ProtocolEditorView.Form.ReflectTable()

    End Sub



    Private Sub ProtocolEditorViewResetTitleEventHandler()

        Dim info = ProtocolEditorView.Headings

        ProtocolEditor.Reorganize(ProtocolEditorView.StartRow, ProtocolEditorView.StartCol, ProtocolEditorView.Headings)

        ProtocolEditorView.ViewDataTable = ProtocolEditor.ReorganizedTable
        ProtocolEditorView.Form.ReflectNewTable()

    End Sub

    Private Sub ProtocolEditorViewRestoreEventHandler()

        ProtocolEditorView.ViewDataTable = ProtocolEditor.OriginalTable
        ProtocolEditorView.Form.ReflectTable()

    End Sub

    Private mUserProtocolConfig = Nothing
    Public Property UserProtocolConfig() As FcsProtocolLibrary.FcsProtocolConfig
        Get
            If mUserProtocolConfig Is Nothing Then mUserProtocolConfig = New FcsProtocolLibrary.FcsProtocolConfig(ProtocolEditorView.CurrentUser)
            Return mUserProtocolConfig
        End Get
        Set(ByVal value As FcsProtocolLibrary.FcsProtocolConfig)
            mUserProtocolConfig = value
        End Set
    End Property

    Private mUserRunList As FcsRunServerLibrary.UserRunList
    Public Property UserRunList() As FcsRunServerLibrary.UserRunList
        Get
            Return mUserRunList
        End Get
        Set(ByVal value As FcsRunServerLibrary.UserRunList)
            mUserRunList = value
        End Set
    End Property

    Private Sub ProtocolEditorViewUserSelectEventHandler()

        UserProtocolConfig = New FcsProtocolLibrary.FcsProtocolConfig(ProtocolEditorView.CurrentUser, True)

        ProtocolEditorView.ProtocolList = UserProtocolConfig.DynProtocolList

        ProtocolEditorView.Form.ReflectProtocolList()

    End Sub

    Private Sub ProtocolEditorViewLoadProtocolEventHandler()

        ProtocolEditorView.FullProtocolSpec = System.IO.Path.Combine(UserProtocolConfig.SelectProtocolServerPath, String.Format("{0}.xml", ProtocolEditorView.ProtocolName))
        ProtocolEditor = New ProtocolEditorNonMicrosoftModel.ProtocolEditorModel(ProtocolEditorView.FullProtocolSpec)
        ProtocolEditorView.ViewDataTable = ProtocolEditor.OriginalTable
        ProtocolEditorView.Form.ReflectTable()

    End Sub

    Private Sub ProtocolEditorViewSaveProtocolEventHandler()

        Dim filepath = System.IO.Path.Combine(UserProtocolConfig.ActualUserProtocolServerPath, String.Format("{0}.xml", ProtocolEditorView.ProtocolName))
        ProtocolEditor = New ProtocolEditorNonMicrosoftModel.ProtocolEditorModel(ProtocolEditorView.ViewDataTable)
        ProtocolEditor.Save_Table(filepath)

        UserProtocolConfig = New FcsProtocolLibrary.FcsProtocolConfig(ProtocolEditorView.CurrentUser)

        ProtocolEditorView.ProtocolList = UserProtocolConfig.ProtocolList
        ProtocolEditorView.Form.ReflectProtocolList()

    End Sub

    Private mDGVPrinter As DGVPrinterHelper.DGVPrinter
    Public Property DGVPrinter() As DGVPrinterHelper.DGVPrinter
        Get
            Return mDGVPrinter
        End Get
        Set(ByVal value As DGVPrinterHelper.DGVPrinter)
            mDGVPrinter = value
        End Set
    End Property


    Private Sub ProtocolEditorViewPrintProtocolEventHandler()

        Dim filepath = System.IO.Path.Combine(UserProtocolConfig.SelectProtocolServerPath, String.Format("{0}.xml", ProtocolEditorView.ProtocolName))
        Dim cd As FileInfo = New FileInfo(filepath)
        DGVPrinter = New DGVPrinterHelper.DGVPrinter
        DGVPrinter.PorportionalColumns = True
        '        Dim Header = "Protocol: " + FormFCSProtocol.ProtocolName + " Created: " + cd.CreationTime
        Dim header = String.Format("{0,-20}  {1,-20}  {2,10}", ProtocolEditorView.CurrentUser, ProtocolEditorView.ProtocolName, cd.LastWriteTime.ToString)

        DGVPrinter.Title = header
        DGVPrinter.TitleFont = New Font(System.Drawing.FontFamily.GenericSansSerif, 12, FontStyle.Bold)
        DGVPrinter.Footer = Environment.UserName
        DGVPrinter.PrintDataGridView(ProtocolEditorView.Form.dgvProtocol)

    End Sub






    ' dgp rev 11/17/08 Create a new default protocol
    Private Sub New_Protocol()

        ProtocolEditorView.ViewDataTable = New DataTable(ProtocolEditorView.ProtocolName)
        Dim Cols As New ArrayList
        Dim idx

        For idx = 0 To 0
            ProtocolEditorView.ViewDataTable.Columns.Add("#Cells")
        Next

        ' dgp rev 5/18/2011 Create a new master file with default name
        '        MasterProtocol = New FCSTable(Cols)

        '       FCSTable.User = UserProtocolView.CurrentUser
        '      MasterProtocol.ProtocolName = String.Format("{0}_{1}", UserProtocolView.CurrentUser, Format(Now(), "yyyyMMdd"))

    End Sub

    Private Sub ProtocolEditorViewNewProtocolEventHandler()

        mEditProtocolView = New EditProtocolView
        EditProtocolView.ProtocolName = String.Format("{0}_{1}", ProtocolEditorView.CurrentUser, CurrentDate)
        EditProtocolView.Form.ReflectName()

        ProtocolEditor = New ProtocolEditorNonMicrosoftModel.ProtocolEditorModel(EditProtocolView.ProtocolName)

        EditProtocolView.ViewDataTable = ProtocolEditor.NewProtocol
        EditProtocolView.Form.ReflectTable()

        AddHandler EditProtocolView.SaveProtocolEvent, AddressOf EditProtocolViewSaveProtocolEventHandler
        EditProtocolView.OpenForm()

        ProtocolEditorView.ProtocolName = EditProtocolView.ProtocolName
        ProtocolEditorView.ProtocolList = UserProtocolConfig.DynProtocolList
        ProtocolEditorView.Form.ReflectProtocolList()

    End Sub

End Class
