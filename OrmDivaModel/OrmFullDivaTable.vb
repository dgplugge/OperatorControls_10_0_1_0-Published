Public Class OrmFullDivaTable

    Public Sub New()


    End Sub

    Private mFullDivaTableList As List(Of DBTableClasses.FullDivaTable)
    Public ReadOnly Property FullDivaTableList() As List(Of DBTableClasses.FullDivaTable)
        Get
            Return mFullDivaTableList
        End Get
    End Property

    Public Event DivaFoundEvent(path As String)
    Public Event DivaRecordDoneEvent(cnt As Integer)

    Private mDBFullDivaTable As DBDivaModel.DBFullDivaTable
    Public Property DBFullDivaTable() As DBDivaModel.DBFullDivaTable
        Get
            Return mDBFullDivaTable
        End Get
        Set(value As DBDivaModel.DBFullDivaTable)
            mDBFullDivaTable = value
        End Set
    End Property

    Private mAbortFlag As Boolean = False
    Public Property AbortFlag() As Boolean
        Get
            Return mAbortFlag
        End Get
        Set(ByVal value As Boolean)
            mAbortFlag = value
        End Set
    End Property

    Private Sub DivaRecordList()

        mRunningFlag = True
        DBFullDivaTable = New DBDivaModel.DBFullDivaTable
        DBFullDivaTable.InitialDBConnect
        For Each item In FullDivaTableList
            If AbortFlag Then
                RaiseEvent DivaFoundEvent("Abort")
                mAbortFlag = False
                Exit For
            End If
            If DBFullDivaTable.CheckPathExists(item.DivaPath) = 0 Then
                DBFullDivaTable.InsertUserPath(item)
                RaiseEvent DivaFoundEvent(String.Format("Insert {0}", item.DivaPath))
            Else
                RaiseEvent DivaFoundEvent(String.Format("Exists {0}", item.DivaPath))
            End If
        Next
        DBFullDivaTable.FinalDBDisconnect()
        mRunningFlag = False

    End Sub

    Private mRunningFlag As Boolean
    Public ReadOnly Property RunningFlag() As Boolean
        Get
            Return mRunningFlag
        End Get
    End Property

    Private mDivaRecordThread As Threading.Thread
    Public ReadOnly Property DivaRecordThread As Threading.Thread
        Get
            Return mDivaRecordThread
        End Get
    End Property

    Public Sub LaunchRecordList(lst As List(Of DBTableClasses.FullDivaTable))

        mFullDivaTableList = lst

        mDivaRecordThread = New Threading.Thread(New Threading.ThreadStart(AddressOf DivaRecordList))
        mDivaRecordThread.Name = "Reserve Scanner"
        mDivaRecordThread.Start()

    End Sub

End Class
