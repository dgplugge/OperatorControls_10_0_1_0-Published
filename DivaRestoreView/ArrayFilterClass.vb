Public Class ArrayFilterClass

    Private AllOff As ArrayList

    Private mFullMachineList
    Public Property FullMachineList As ArrayList
        Get
            Return mFullMachineList
        End Get
        Set(value As ArrayList)
            mFullMachineList = value
        End Set
    End Property

    Private mFullUserList As ArrayList
    Public Property FullUserList As ArrayList
        Get
            Return mFullUserList
        End Get
        Set(value As ArrayList)
            mFullUserList = value
        End Set
    End Property

    Private mUniqueRunList As ArrayList
    Public Property UniqueRunList() As ArrayList
        Get
            Return mUniqueRunList
        End Get
        Set(ByVal value As ArrayList)
            mUniqueRunList = value
        End Set
    End Property

    Private mUniqueDateList As ArrayList
    Public Property UniqueDateList() As ArrayList
        Get
            Return mUniqueDateList
        End Get
        Set(ByVal value As ArrayList)
            mUniqueDateList = value
        End Set
    End Property

    Private mSearchUser As String
    Public Property SearchUser() As String
        Get
            Return mSearchUser
        End Get
        Set(ByVal value As String)
            mSearchUser = value
        End Set
    End Property

    Private mSearchRun As String
    Public Property SearchRun() As String
        Get
            Return mSearchRun
        End Get
        Set(ByVal value As String)
            mSearchRun = value
        End Set
    End Property

    Private mSearchDate As String
    Public Property SearchDate() As String
        Get
            Return mSearchDate
        End Get
        Set(ByVal value As String)
            mSearchDate = value
        End Set
    End Property

    Private mFilterHash As Hashtable
    Public Property FilterHash() As Hashtable
        Get
            Return mFilterHash
        End Get
        Set(ByVal value As Hashtable)
            mFilterHash = value
        End Set
    End Property

    Private mFullRunList As ArrayList
    Public Property FullRunList() As ArrayList
        Get
            Return mFullRunList
        End Get
        Set(ByVal value As ArrayList)
            mFullRunList = value
        End Set
    End Property


    Private mFullDateList As ArrayList
    Public Property FullDateList() As ArrayList
        Get
            Return mFullDateList
        End Get
        Set(ByVal value As ArrayList)
            mFullDateList = value
        End Set
    End Property


    Private mUniqueRunIndices = Nothing
    Public ReadOnly Property UniqueRunIndices() As ArrayList
        Get
            If mUniqueRunIndices Is Nothing Then CalcRunBasedIndices()
            Return mUniqueRunIndices
        End Get
    End Property

    Public Sub ResetRunIndices()

        mUniqueRunIndices = New ArrayList
        Dim cnt = 0

        For Each item In UniqueRunList
            mUniqueRunIndices.Add(cnt)
            cnt += 1
        Next

    End Sub

    Public Sub ResetMachineIndices()

        mUniqueMachineIndices = New ArrayList
        Dim cnt = 0

        For Each item In UniqueMachineList
            mUniqueMachineIndices.Add(cnt)
            cnt += 1
        Next

    End Sub

    Public Sub ResetUserIndices()

        mUniqueUserIndices = New ArrayList
        Dim cnt = 0

        For Each item In UniqueUserList
            mUniqueUserIndices.Add(cnt)
            cnt += 1
        Next

    End Sub

    Public Sub ResetDateIndices()

        mUniqueDateIndices = New ArrayList
        Dim cnt = 0

        For Each item In UniqueDateList
            mUniqueDateIndices.Add(cnt)
            cnt += 1
        Next

    End Sub

    Public Sub CalcRunBasedIndices()

        mUniqueRunIndices = New ArrayList
        Dim cnt = 0

        For Each item In UniqueRunList
            If item.ToString.ToLower.Contains(RunWild) Then
                mUniqueRunIndices.Add(cnt)
            End If
            cnt += 1
        Next

    End Sub

    Private mUniqueUserList As ArrayList
    Public Property UniqueUserList() As ArrayList
        Get
            Return mUniqueUserList
        End Get
        Set(ByVal value As ArrayList)
            mUniqueUserList = value
        End Set
    End Property

    Public Sub ChangeUserWild(wild As String)

        mFilteredArrayUser = Nothing
        mUserWild = wild

    End Sub

    Public Sub ChangeRunWild(wild As String)

        mFilteredArrayRun = Nothing
        mRunWild = wild

    End Sub

    Public Sub ChangeMachineWild(wild As String)

        mFilteredArrayMachine = Nothing
        mMachineWild = wild

    End Sub

    Public Sub ChangeDateWild(wild As String)

        mFilteredArrayDate = Nothing
        mDateWild = wild

    End Sub

    Private mUserWild As String
    Public ReadOnly Property UserWild() As String
        Get
            Return mUserWild
        End Get
    End Property

    Private mRunWild As String
    Public ReadOnly Property RunWild() As String
        Get
            Return mRunWild
        End Get
    End Property

    Private mMachineWild As String
    Public ReadOnly Property MachineWild() As String
        Get
            Return mMachineWild
        End Get
    End Property

    Private mDateWild As String
    Public ReadOnly Property DateWild() As String
        Get
            Return mDateWild
        End Get
    End Property

    Private mFilteredArrayUser = Nothing
    Public ReadOnly Property FilteredArrayUser() As ArrayList
        Get
            If mFilteredArrayUser Is Nothing Then
                mFilteredArrayUser = New ArrayList
                For Each item In FullUserList
                    If item.ToString.ToLower.Contains(UserWild) Then
                        mFilteredArrayUser.Add(True)
                    Else
                        mFilteredArrayUser.Add(False)
                    End If
                Next
            End If
            Return mFilteredArrayUser
        End Get
    End Property

    Private mFilteredArrayRun = Nothing
    Public ReadOnly Property FilteredArrayRun() As ArrayList
        Get
            If mFilteredArrayRun Is Nothing Then
                mFilteredArrayRun = New ArrayList
                For Each item In FullRunList
                    If item.ToString.ToLower.Contains(RunWild) Then
                        mFilteredArrayRun.Add(True)
                    Else
                        mFilteredArrayRun.Add(False)
                    End If
                Next
            End If
            Return mFilteredArrayRun
        End Get
    End Property

    Private mFilteredArrayMachine = Nothing
    Public ReadOnly Property FilteredArrayMachine() As ArrayList
        Get
            If mFilteredArrayMachine Is Nothing Then
                mFilteredArrayMachine = New ArrayList
                For Each item In FullMachineList
                    If item.ToString.ToLower.Contains(MachineWild) Then
                        mFilteredArrayMachine.Add(True)
                    Else
                        mFilteredArrayMachine.Add(False)
                    End If
                Next
            End If
            Return mFilteredArrayMachine
        End Get
    End Property

    Private mFilteredArrayDate = Nothing
    Public ReadOnly Property FilteredArrayDate() As ArrayList
        Get
            If mFilteredArrayDate Is Nothing Then
                mFilteredArrayDate = New ArrayList
                For Each item In FullDateList
                    If item.ToString.ToLower.Contains(DateWild) Then
                        mFilteredArrayDate.Add(True)
                    Else
                        mFilteredArrayDate.Add(False)
                    End If
                Next
            End If
            Return mFilteredArrayDate
        End Get
    End Property

    Private FullUsermatch As ArrayList

    Private mUniqueUserIndices = Nothing
    Public ReadOnly Property UniqueUserIndices() As ArrayList
        Get
            If mUniqueUserIndices Is Nothing Then CalcUserBasedIndices()
            Return mUniqueUserIndices
        End Get
    End Property


    Public Sub CalcUserBasedIndices()

        mUniqueUserIndices = New ArrayList
        Dim cnt = 0

        For Each item In UniqueUserList
            If item.ToString.ToLower.Contains(UserWild) Then
                mUniqueUserIndices.Add(cnt)
            End If
            cnt += 1
        Next

    End Sub

    Private mCurrentUniqueMachine As ArrayList
    Public Property UniqueMachineList() As ArrayList
        Get
            Return mCurrentUniqueMachine
        End Get
        Set(ByVal value As ArrayList)
            mCurrentUniqueMachine = value
        End Set
    End Property


    Private mUniqueMachineIndices = Nothing
    Public ReadOnly Property UniqueMachineIndices() As ArrayList
        Get
            If mUniqueMachineIndices Is Nothing Then CalcMachineBasedIndices()
            Return mUniqueMachineIndices
        End Get
    End Property

    Public Sub CalcMachineBasedIndices()

        mUniqueMachineIndices = New ArrayList
        Dim cnt = 0

        For Each item In UniqueMachineList
            If item.ToString.ToLower.Contains(MachineWild) Then
                mUniqueMachineIndices.Add(cnt)
            End If
            cnt += 1
        Next

    End Sub

    Private mTogUser As Boolean
    Public Property TogUser() As Boolean
        Get
            Return mTogUser
        End Get
        Set(ByVal value As Boolean)
            mTogUser = value
        End Set
    End Property

    Private mTogDate As Boolean
    Public Property TogDate() As Boolean
        Get
            Return mTogDate
        End Get
        Set(ByVal value As Boolean)
            mTogDate = value
        End Set
    End Property

    Public ReadOnly Property StateArrayMachine As ArrayList
        Get
            If TogMachine Then
                Return FilteredArrayMachine
            Else
                Return AllOn
            End If
        End Get
    End Property

    Public ReadOnly Property StateArrayDate As ArrayList
        Get
            If TogDate Then
                Return FilteredArrayDate
            Else
                Return AllOn
            End If
        End Get
    End Property

    Public ReadOnly Property StateArrayUser As ArrayList
        Get
            If TogUser Then
                Return FilteredArrayUser
            Else
                Return AllOn
            End If
        End Get
    End Property

    Public ReadOnly Property StateArrayRun As ArrayList
        Get
            If TogRun Then
                Return FilteredArrayRun
            Else
                Return AllOn
            End If
        End Get
    End Property

    Private mTogMachine As Boolean
    Public Property TogMachine() As Boolean
        Get
            Return mTogMachine
        End Get
        Set(ByVal value As Boolean)
            mTogMachine = value
        End Set
    End Property

    Private mTogRun As Boolean
    Public Property TogRun() As Boolean
        Get
            Return mTogRun
        End Get
        Set(ByVal value As Boolean)
            mTogRun = value
        End Set
    End Property

    Public ReadOnly Property CurrentState As ArrayList
        Get
            Dim tmp = New ArrayList
            For idx = 0 To FullUserList.Count - 1
                If StateArrayRun(idx) And StateArrayUser(idx) And StateArrayMachine(idx) And StateArrayDate(idx) Then tmp.Add(idx)
            Next
            Return tmp
        End Get
    End Property

    Private mAllOn = Nothing
    Public ReadOnly Property AllOn As ArrayList
        Get
            If mAllOn Is Nothing Then
                mAllOn = New ArrayList
                For Each item In FullUserList
                    mAllOn.add(True)
                Next
            End If
            Return mAllOn
        End Get
    End Property

    Private mUniqueDateIndices = Nothing
    Public ReadOnly Property UniqueDateIndices() As ArrayList
        Get
            If mUniqueDateIndices Is Nothing Then CalcDateBasedIndices()
            Return mUniqueDateIndices
        End Get
    End Property


    Public Sub CalcDateBasedIndices()

        mUniqueDateIndices = New ArrayList
        Dim cnt = 0

        For Each item In UniqueDateList
            If item.ToString.ToLower.Contains(DateWild) Then
                mUniqueDateIndices.Add(cnt)
            End If
            cnt += 1
        Next

    End Sub

    Private SkipReflect As Boolean = False
    Private Skip As Boolean = False

    Public Sub MultipleTog(key As String, state As Boolean)

        If Skip Then Exit Sub
        Skip = True

        If Not FilterHash.ContainsKey(key) Then Exit Sub
        FilterHash(key) = state

        Skip = False

    End Sub

    Public Sub OnlyOneTog(key As String, state As Boolean)

        If Skip Then Exit Sub
        Skip = True

        If Not FilterHash.ContainsKey(key) Then Exit Sub
        Dim keys = FilterHash.Keys
        Dim tmp As New Hashtable
        For Each item In keys
            If item = key Then
                tmp.Add(item, state)
            Else
                tmp.Add(item, False)
            End If
        Next
        FilterHash = tmp

        Skip = False

    End Sub

    Sub ChangeRunIndices(Flag As Boolean)

        If Flag Then
            CalcRunBasedIndices()
        Else
            ResetRunIndices()
        End If

    End Sub

    Sub ChangeUserIndices(Flag As Boolean)

        If Flag Then
            CalcUserBasedIndices()
        Else
            ResetUserIndices()
        End If

    End Sub

    Sub ChangeMachineIndices(Flag As Boolean)

        If Flag Then
            CalcMachineBasedIndices()
        Else
            ResetMachineIndices()
        End If

    End Sub

    Sub ChangeDateIndices(Flag As Boolean)

        If Flag Then
            CalcDateBasedIndices()
        Else
            ResetDateIndices()
        End If

    End Sub

End Class
