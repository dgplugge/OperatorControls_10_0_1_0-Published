Public Class NciDivaXmlPresenter

    Private mNciDivaXmlView = Nothing
    Public ReadOnly Property NciDivaXmlView() As NciDivaXmlView.NciDivaXmlView
        Get
            If mNciDivaXmlView Is Nothing Then mNciDivaXmlView = New NciDivaXmlView.NciDivaXmlView
            Return mNciDivaXmlView
        End Get
    End Property

    Public Sub OpenPresenter()

        AddHandler NciDivaXmlView.LoadEvent, AddressOf NciDivaXmlViewLoadEventHandler
        AddHandler NciDivaXmlView.SelectDivaEvent, AddressOf NciDivaXmlViewSelectDivaEventHandler
        AddHandler NciDivaXmlView.SaveXmlEvent, AddressOf NciDivaXmlViewSaveXmlEventHandler
        AddHandler NciDivaXmlView.AnalyzeXmlEvent, AddressOf NciDivaXmlViewAnalyzeXmlEventHandler
        AddHandler NciDivaXmlView.ClearEvent, AddressOf NciDivaXmlViewClearEventHandler
        AddHandler NciDivaXmlView.EditEvent, AddressOf NciDivaXmlViewEditEventHandler
        AddHandler NciDivaXmlView.AddDepartedEvent, AddressOf NciDivaXmlViewAddDepartedEventHandler
        AddHandler NciDivaXmlView.SetUserEvent, AddressOf NciDivaXmlViewSetUserEventHandler
        AddHandler NciDivaXmlView.AssignUserEvent, AddressOf NciDivaXmlViewAssignUserEventHandler
        AddHandler NciDivaXmlView.ModifyNCIEvent, AddressOf NciDivaXmlViewModifyNCIEventHandler

        NciDivaXmlView.OpenForm()

    End Sub

    Private Sub NciDivaXmlViewModifyNCIEventHandler()

        NciDivaXml.LockInModifications()

        NciDivaXmlView.CurrentNciXElement = NciDivaXml.OriginalNciXElement(0)
        NciDivaXmlView.Form.ReflectCurrentNciXElement()

        NciDivaXmlView.SaveFlag = NciDivaXml.ChangedFlag
        NciDivaXmlView.Form.ReflectSaveFlag()

    End Sub

    Private Sub NciDivaXmlViewAssignUserEventHandler()

        If NciDivaXml.AssignedNCIUser = NciDivaXmlView.CurrentNihUser Then Exit Sub
        NciDivaXml.ModifyUser(NciDivaXmlView.CurrentNihUser)

        NciDivaXmlView.ModifiedNciXElement = NciDivaXml.ModifiedNciXElement(0)
        NciDivaXmlView.Form.ReflectModifiedNciXElement()

        NciDivaXmlView.SaveFlag = NciDivaXml.ChangedFlag
        NciDivaXmlView.Form.ReflectSaveFlag()

    End Sub

    Private Sub NciDivaXmlViewSetUserEventHandler()

        If NciDivaXml.AssignedNCIUser = NciDivaXmlView.CurrentNihUser Then Exit Sub
        NciDivaXml.ModifyUser(NciDivaXmlView.CurrentNihUser)

        NciDivaXmlView.ModifiedNciXElement = NciDivaXml.ModifiedNciXElement(0)
        NciDivaXmlView.Form.ReflectModifiedNciXElement()

        NciDivaXmlView.SaveFlag = NciDivaXml.ChangedFlag
        NciDivaXmlView.Form.ReflectSaveFlag()

    End Sub

    Private mFlowLabDepartedPresenter = Nothing
    Public ReadOnly Property FlowLabDepartedPresenter() As FlowLabGroupPresenter.FlowLabDepartedPresenter
        Get
            If mFlowLabDepartedPresenter Is Nothing Then mFlowLabDepartedPresenter = New FlowLabGroupPresenter.FlowLabDepartedPresenter
            Return mFlowLabDepartedPresenter
        End Get
    End Property

    Private Sub NciDivaXmlViewAddDepartedEventHandler()

        FlowLabDepartedPresenter.OpenPresenter()
        AssignUserList()
        NciDivaXmlView.Form.ReflectUsers()

    End Sub

    Private Sub NciDivaXmlViewEditEventHandler()

        Dim results = Shell("C:\Program Files\TextPad 8\TextPad.exe " & NciDivaXml.LocalSpec, vbNormalFocus)

    End Sub

    Private Sub NciDivaXmlViewClearEventHandler()

        NciDivaXml.SaveNoNci()

        NciDivaXmlViewSelectDivaEventHandler()

    End Sub

    Private Sub NciDivaXmlViewAnalyzeXmlEventHandler()

        NciDivaXml.AnalyzeNCI()
        NciDivaXml.IncorporateNCI()

        NciDivaXmlView.ExperInfoDataTable = NciDivaXml.ExperInfoDataTable
        NciDivaXmlView.Form.ReflectExperInfoDataTable()

        NciDivaXmlView.ModifiedNciXElement = NciDivaXml.ModifiedNciXElement(0)
        NciDivaXmlView.Form.ReflectModifiedNciXElement()

        NciDivaXmlView.SaveFlag = NciDivaXml.ChangedFlag
        NciDivaXmlView.Form.ReflectSaveFlag()

    End Sub

    Private Sub NciDivaXmlViewSaveXmlEventHandler()

        NciDivaXml.SaveModifications()

        NciDivaXmlViewSelectDivaEventHandler()

        NciDivaXmlView.SaveFlag = NciDivaXml.ChangedFlag
        NciDivaXmlView.Form.ReflectSaveFlag()

    End Sub

    Private mNciDivaXml As NciDivaXmlModel.NciDivaXml
    Public Property NciDivaXml() As NciDivaXmlModel.NciDivaXml
        Get
            Return mNciDivaXml
        End Get
        Set(ByVal value As NciDivaXmlModel.NciDivaXml)
            mNciDivaXml = value
        End Set
    End Property

    ' xyzzy
    Private Sub NciDivaXmlViewSelectDivaEventHandler()

        NciDivaXml = New NciDivaXmlModel.NciDivaXml(NciDivaXmlView.CurrentExperPath)

        If NciDivaXml.OriginalUserFlag Then
            NciDivaXmlView.CurrentNihUser = NciDivaXml.AssignedNCIUser
        Else
            MatchName = New NciDivaXmlModel.NciDivaXmlMatch(NciDivaXml.ExperimentName, NciDivaXmlView.UserList)
            MatchName.Match()
            NciDivaXmlView.CurrentNihUser = MatchName.MatchName
        End If

        NciDivaXmlView.Form.ReflectUsers()

        If NciDivaXml.ValidNciXml() Then
            NciDivaXmlView.CurrentNciXElement = NciDivaXml.OriginalNciXElement(0)
        Else
            NciDivaXmlView.CurrentNciXElement = New XElement("NoNCI")
        End If
        NciDivaXmlView.Form.ReflectCurrentNciXElement()

        NciDivaXmlView.SaveFlag = NciDivaXml.ChangedFlag
        NciDivaXmlView.Form.ReflectSaveFlag()

    End Sub

    Private mDivaRoot As String = "D:\DivaExper"
    Public Property DivaRoot() As String
        Get
            Return mDivaRoot
        End Get
        Set(ByVal value As String)
            mDivaRoot = value
        End Set
    End Property

    Private mUNCPathRoot As String = "D:\DivaExper"
    Public Property UNCPathRoot() As String
        Get
            Return mUNCPathRoot
        End Get
        Set(ByVal value As String)
            mUNCPathRoot = value
        End Set
    End Property

    Private mUNCDivaScan As UNCPathModel.UNCDivaScan
    Public Property UNCDivaScan() As UNCPathModel.UNCDivaScan
        Get
            Return mUNCDivaScan
        End Get
        Set(ByVal value As UNCPathModel.UNCDivaScan)
            mUNCDivaScan = value
        End Set
    End Property

    Private Sub AssignUserList()

        Dim curlst = (From row In FlowLabGroupDatabase.FlowLabGroup.FlowLabGroupTableAdapter.GetData
                      Select row.NihUser.ToLower.Trim).ToList
        curlst.AddRange((From row In FlowLabGroupDatabase.FlowLabDeparted.FlowLabDepartedTableAdapter.GetData
                         Select row.NihUser.ToLower.Trim).ToList)
        NciDivaXmlView.UserList = (From row In curlst Order By row).ToList

    End Sub

    Private mMatchName As NciDivaXmlModel.NciDivaXmlMatch
    Public Property MatchName() As NciDivaXmlModel.NciDivaXmlMatch
        Get
            Return mMatchName
        End Get
        Set(ByVal value As NciDivaXmlModel.NciDivaXmlMatch)
            mMatchName = value
        End Set
    End Property

    Private Sub NciDivaXmlViewLoadEventHandler()

        AssignUserList()

        NciDivaXmlView.Form.ReflectUsers()

        NciDivaXmlView.Status = "Scanning for Diva"
        NciDivaXmlView.Form.ReflectStatus()

        UNCDivaScan = New UNCPathModel.UNCDivaScan(UNCPathRoot)

        AddHandler UNCDivaScan.CurrentScanEvent, AddressOf UNCDivaScanCurrentScanEventHandler
        AddHandler UNCDivaScan.ScanDoneEvent, AddressOf UNCDivaScanScanDoneEventHandler

        UNCDivaScan.LaunchDivaScanPathOnly()

    End Sub

    Private Sub UNCDivaScanScanDoneEventHandler(cnt As Integer)

        NciDivaXmlView.Status = String.Format("{0} Experiments found", UNCDivaScan.DivaPathOnlyList.Count)
        NciDivaXmlView.Form.ReflectStatus()

        NciDivaXmlView.DivaPathOnlyList = (From row In UNCDivaScan.DivaPathOnlyList Select row.UNCPath).ToList
        NciDivaXmlView.Form.ReflectDivaPathOnlyList

    End Sub

    Private Sub UNCDivaScanCurrentScanEventHandler(path As String)


    End Sub

End Class
