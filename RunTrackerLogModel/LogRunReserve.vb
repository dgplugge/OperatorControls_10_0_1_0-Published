Public Class LogRunReserve

    Private mCurrentUser As String
    Public ReadOnly Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
    End Property

    Private mCurrentMachine As String
    Public ReadOnly Property CurrentMachine() As String
        Get
            Return mCurrentMachine
        End Get
    End Property

    Private mCurrentReserve As String
    Public ReadOnly Property CurrentReserve() As String
        Get
            Return mCurrentReserve
        End Get
    End Property

    Public Sub New(user As String)

        mCurrentUser = user

    End Sub

    Private mReserveLogList = Nothing
    Public ReadOnly Property ReserveLogList() As ArrayList
        Get
            If mReserveLogList Is Nothing Then GetReserveInfo()
            Return mReserveLogList
        End Get
    End Property

    Private mReserveLogDateList = Nothing
    Public ReadOnly Property ReserveLogDateList() As ArrayList
        Get
            If mReserveLogDateList Is Nothing Then GetReserveInfo()
            Return mReserveLogDateList
        End Get
    End Property

    Private mReserveLogMachineList = Nothing
    Public ReadOnly Property ReserveLogMachineList() As ArrayList
        Get
            If mReserveLogMachineList Is Nothing Then GetReserveInfo()
            Return mReserveLogMachineList
        End Get
    End Property

    Private mReserveUnloggedList = Nothing
    Public ReadOnly Property ReserveUnloggedList() As ArrayList
        Get
            If mReserveUnloggedList Is Nothing Then GetReserveInfo()
            Return mReserveUnloggedList
        End Get
    End Property

    Public Sub AssignFilterList(lst As ArrayList)

        mFilteredList = lst

    End Sub

    Private mFilteredList As ArrayList = New ArrayList
    Public ReadOnly Property FilteredList() As ArrayList
        Get
            Return mFilteredList
        End Get
    End Property

    Private mRunTrackerLogList As RunTrackerLogList
    Public Property RunTrackerLogList() As RunTrackerLogList
        Get
            Return mRunTrackerLogList
        End Get
        Set(ByVal value As RunTrackerLogList)
            mRunTrackerLogList = value
        End Set
    End Property

    Private Sub GetReserveInfo()

        mReserveLogDateList = New ArrayList
        mReserveLogMachineList = New ArrayList
        mReserveLogList = New ArrayList
        mReserveUnloggedList = New ArrayList

        RunTrackerLogList = New RunTrackerLogList(CurrentUser)
        If System.IO.File.Exists(RunTrackerSpecs.RemoteDatabase) Then
            Try
                Dim Reserves = XElement.Load(RunTrackerSpecs.RemoteDatabase)
                Dim found = From info In Reserves.Elements
                            Where info.Name.ToString = CurrentUser
                If Not found.Count = 0 Then
                    For Each item In found
                        Dim current = item.Attribute("Reserve").Value
                        If FilteredList.Contains(current) Then
                            mReserveLogDateList.add(item.Attribute("Date").Value)
                            mReserveLogList.add(item.Attribute("Reserve").Value)
                            mReserveLogMachineList.add(item.Attribute("Machine").Value)
                        End If
                    Next
                End If
            Catch ex As Exception

            End Try
        End If

        For Each item In mFilteredList

            If Not mReserveLogList.contains(item) Then mReserveUnloggedList.add(item)

        Next

    End Sub

    Private Function AppendUpgradeLog() As Boolean

        Try

            '            Dim lastEntry As XElement = ReserveRunXml.Elements("ReserveList")
            '            lastEntry.AddBeforeSelf(RunReserveElement)
            ReserveRunXml.Save(RunTrackerSpecs.RemoteDatabase)
        Catch ex As Exception
            Return False
        End Try
        Return True

    End Function

    Private mReserveRunXml = Nothing
    Public ReadOnly Property ReserveRunXml As XElement
        Get
            If mReserveRunXml Is Nothing Then
                If System.IO.File.Exists(RunTrackerSpecs.RemoteDatabase()) Then
                    mReserveRunXml = XElement.Load(RunTrackerSpecs.RemoteDatabase())
                    mReserveRunXml.AddFirst(RunReserveElement)
                Else
                    mReserveRunXml = New XElement("ReserveList", RunReserveElement)
                End If
            End If
            Return mReserveRunXml
        End Get
    End Property

    Private ReadOnly Property RunReserveElement() As XElement
        Get
            Try
                RunReserveElement =
                                      New XElement(CurrentUser,
                                                   New XAttribute("Machine", CurrentMachine),
                                                   New XAttribute("Date", DateTime.Now),
                                                   New XAttribute("Reserve", CurrentReserve)
                                    )

            Catch ex As Exception
                RunReserveElement =
                                      New XElement("Timestamp", New XAttribute("modified", DateTime.Now),
                                      New XElement("Error", ex.Message))
            End Try

            Return RunReserveElement
        End Get
    End Property

    Public Sub LogNewReserve(machine As String, reserve As String)

        mCurrentMachine = machine
        mCurrentReserve = reserve
        AppendUpgradeLog()

    End Sub


End Class
