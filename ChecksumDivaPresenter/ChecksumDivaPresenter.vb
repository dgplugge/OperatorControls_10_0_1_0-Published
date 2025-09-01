Imports System.Security.AccessControl

Public Class ChecksumDivaPresenter

    Private mChecksumDivaView = Nothing
    Public ReadOnly Property ChecksumDivaView() As ChecksumDivaView.ChecksumDivaView
        Get
            If mChecksumDivaView Is Nothing Then mChecksumDivaView = New ChecksumDivaView.ChecksumDivaView
            Return mChecksumDivaView
        End Get
    End Property

    Private Shared mComputer As String = Environment.MachineName
    Public Shared ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Private mDivaTablesList = Nothing
    Public ReadOnly Property DivaTablesList() As List(Of String)
        Get
            If mDivaTablesList Is Nothing Then
                mDivaTablesList = New List(Of String)
                mDivaTablesList.Add("LocalServerDivaInfo")
                '                mDivaTablesList.Add("FullDivaTable")
                '                mDivaTablesList.Add("UNCDivaPathTable")
                '                mDivaTablesList.Add("DivaUserPaths")
                mDivaTablesList.Add("IsilonTransferLog")
                mDivaTablesList.Add("FCSRunLocation")
                mDivaTablesList.Add("DivaArchiveLog")
            End If
            Return mDivaTablesList
        End Get
    End Property

    Public Sub OpenPresenter()

        ChecksumDivaView.DivaTablesList = DivaTablesList

        AddHandler ChecksumDivaView.LoadEvent, AddressOf ChecksumDivaViewLoadEventHandler
        AddHandler ChecksumDivaView.SelectTableEvent, AddressOf ChecksumDivaViewSelectTableEventHandler
        AddHandler ChecksumDivaView.SelectCompTableEvent, AddressOf ChecksumDivaViewSelectCompTableEventHandler
        AddHandler ChecksumDivaView.SelectChecksumEvent, AddressOf ChecksumDivaViewSelectChecksumEventHandler

        ChecksumDivaView.Version = String.Format("{0} - {1}", SoftwarePackages.VerInfo.AssemblyName, SoftwarePackages.VerInfo.AssemblyVersion)
        ChecksumDivaView.OpenForm()

    End Sub

    Private mChecksumDivaLocator As ChecksumDivaModel.ChecksumDivaLocator
    Public Property ChecksumDivaLocator() As ChecksumDivaModel.ChecksumDivaLocator
        Get
            Return mChecksumDivaLocator
        End Get
        Set(ByVal value As ChecksumDivaModel.ChecksumDivaLocator)
            mChecksumDivaLocator = value
        End Set
    End Property

    Private Sub ChecksumDivaViewSelectChecksumEventHandler()

        ChecksumDivaLocator = New ChecksumDivaModel.ChecksumDivaLocator(ChecksumDivaView.CurrentChecksum)
        ChecksumDivaView.PathMatches = ChecksumDivaLocator.PathMatches
        ChecksumDivaView.Form.ReflectPathMatches

    End Sub

    Private Function EnumName(Of T)(ByVal value As T) As String
        Return [Enum].GetName(GetType(T), value)
    End Function
    Private Sub EnumInfo()
        Dim i As Integer = CInt(TypeLibrary.ChecksumTableTypes.ChecksumTableState.FullDivaTable)
        Dim day As TypeLibrary.ChecksumTableTypes.ChecksumTableState = CType(3, TypeLibrary.ChecksumTableTypes.ChecksumTableState)
        Dim name As String = TypeLibrary.ChecksumTableTypes.ChecksumTableState.FullDivaTable.ToString()
        Dim fun As String = [Enum].GetName(GetType(TypeLibrary.ChecksumTableTypes.ChecksumTableState), 6)
        Dim agh As String = [Enum].GetName(GetType(TypeLibrary.ChecksumTableTypes.ChecksumTableState), TypeLibrary.ChecksumTableTypes.ChecksumTableState.FullDivaTable)
        Dim wed As String = EnumName(TypeLibrary.ChecksumTableTypes.ChecksumTableState.FullDivaTable)
        Dim apt As TypeLibrary.ChecksumTableTypes.ChecksumTableState = CType([Enum].Parse(GetType(TypeLibrary.ChecksumTableTypes.ChecksumTableState), "FullDivaTable"), TypeLibrary.ChecksumTableTypes.ChecksumTableState)
        Dim days As TypeLibrary.ChecksumTableTypes.ChecksumTableState() = CType([Enum].GetValues(GetType(TypeLibrary.ChecksumTableTypes.ChecksumTableState)), TypeLibrary.ChecksumTableTypes.ChecksumTableState())
        Dim names As String() = [Enum].GetNames(GetType(TypeLibrary.ChecksumTableTypes.ChecksumTableState))
    End Sub
    Private Sub ChecksumDivaViewSelectCompTableEventHandler()

        CurrentCompChecksumTableState = CType([Enum].Parse(GetType(TypeLibrary.ChecksumTableTypes.ChecksumTableState), ChecksumDivaView.CurrentCompTable), TypeLibrary.ChecksumTableTypes.ChecksumTableState)

        '        CurrentCompChecksumTableState = CType(ChecksumDivaView.CurrentTableIndex, TypeLibrary.ChecksumTableTypes.ChecksumTableState)

        CompChecksumDivaList = New ChecksumDivaModel.ChecksumDivaList(CurrentCompChecksumTableState)

        ChecksumDivaView.Status = String.Format("{0} comp checksums", CompChecksumDivaList.ChecksumList.Count)
        ChecksumDivaView.Form.ReflectStatus()

        ChecksumDivaView.CompChecksumList = CompChecksumDivaList.ChecksumList
        ChecksumDivaView.Form.ReflectCompChecksumList()


    End Sub

    Private mCurrentCompChecksumTableState As TypeLibrary.ChecksumTableTypes.ChecksumTableState
    Public Property CurrentCompChecksumTableState() As TypeLibrary.ChecksumTableTypes.ChecksumTableState
        Get
            Return mCurrentCompChecksumTableState
        End Get
        Set(ByVal value As TypeLibrary.ChecksumTableTypes.ChecksumTableState)
            mCurrentCompChecksumTableState = value
        End Set
    End Property

    Private mCurrentChecksumTableState As TypeLibrary.ChecksumTableTypes.ChecksumTableState
    Public Property CurrentChecksumTableState() As TypeLibrary.ChecksumTableTypes.ChecksumTableState
        Get
            Return mCurrentChecksumTableState
        End Get
        Set(ByVal value As TypeLibrary.ChecksumTableTypes.ChecksumTableState)
            mCurrentChecksumTableState = value
        End Set
    End Property

    Private mChecksumDivaList As ChecksumDivaModel.ChecksumDivaList
    Public Property ChecksumDivaList() As ChecksumDivaModel.ChecksumDivaList
        Get
            Return mChecksumDivaList
        End Get
        Set(ByVal value As ChecksumDivaModel.ChecksumDivaList)
            mChecksumDivaList = value
        End Set
    End Property

    Private mCompChecksumDivaList As ChecksumDivaModel.ChecksumDivaList
    Public Property CompChecksumDivaList() As ChecksumDivaModel.ChecksumDivaList
        Get
            Return mCompChecksumDivaList
        End Get
        Set(ByVal value As ChecksumDivaModel.ChecksumDivaList)
            mCompChecksumDivaList = value
        End Set
    End Property

    Private Sub ChecksumDivaViewSelectTableEventHandler()

        'CurrentChecksumTableState = CType(ChecksumDivaView.CurrentTableIndex, TypeLibrary.ChecksumTableTypes.ChecksumTableState)

        CurrentChecksumTableState = CType([Enum].Parse(GetType(TypeLibrary.ChecksumTableTypes.ChecksumTableState), ChecksumDivaView.CurrentTable), TypeLibrary.ChecksumTableTypes.ChecksumTableState)

        ChecksumDivaList = New ChecksumDivaModel.ChecksumDivaList(CurrentChecksumTableState)

        ChecksumDivaView.Status = String.Format("{0} checksums", ChecksumDivaList.ChecksumList.Count)
        ChecksumDivaView.Form.ReflectStatus()

        ChecksumDivaView.ChecksumList = ChecksumDivaList.ChecksumList
        ChecksumDivaView.Form.ReflectChecksumList()

        ChecksumDivaView.CompDivaTablesList = New List(Of String)
        For idx = 0 To ChecksumDivaView.DivaTablesList.Count - 1
            If Not ChecksumDivaView.CurrentCompTableIndex = idx Then
                ChecksumDivaView.CompDivaTablesList.Add(ChecksumDivaView.DivaTablesList(idx))
            End If
        Next
        ChecksumDivaView.Form.ReflectCompDivaTablesList()

    End Sub

    Private Sub ChecksumDivaViewLoadEventHandler()


        '        EnumInfo()

        ChecksumDivaView.Form.ReflectDivaTablesList()

    End Sub

End Class
