Public Class ScheduleViewList

    Private mScheduleEntries As List(Of ScheduleViewInfo)
    Public Property ScheduleEntries() As List(Of ScheduleViewInfo)
        Get
            Return mScheduleEntries
        End Get
        Set(ByVal value As List(Of ScheduleViewInfo))
            mScheduleEntries = value
        End Set
    End Property

    Private mUserColorList = Nothing
    Public Property UserColorList() As List(Of Color)
        Get
            If mUserColorList Is Nothing Then
                mUserColorList = New List(Of Color)
                mUserColorList.add(Color.Yellow)
                mUserColorList.add(Color.LightBlue)
                mUserColorList.add(Color.LightCoral)
                mUserColorList.add(Color.LightCyan)
                mUserColorList.add(Color.LightGreen)
                mUserColorList.add(Color.LightGoldenrodYellow)
                mUserColorList.add(Color.LightSalmon)
                mUserColorList.add(Color.LightSkyBlue)
                mUserColorList.add(Color.LightPink)
                mUserColorList.add(Color.LightSeaGreen)
                mUserColorList.add(Color.LightSteelBlue)
                mUserColorList.add(Color.LightSlateGray)
                mUserColorList.add(Color.PaleVioletRed)
                mUserColorList.add(Color.PaleGoldenrod)
                mUserColorList.add(Color.PaleTurquoise)
                mUserColorList.add(Color.AntiqueWhite)
                mUserColorList.add(Color.Coral)
                mUserColorList.add(Color.Lavender)
                mUserColorList.add(Color.Pink)
                mUserColorList.add(Color.SkyBlue)
                mUserColorList.add(Color.LemonChiffon)
                mUserColorList.add(Color.Salmon)
                mUserColorList.add(Color.SandyBrown)
                mUserColorList.add(Color.MediumTurquoise)
                mUserColorList.add(Color.MediumOrchid)
                mUserColorList.add(Color.Aquamarine)
                mUserColorList.add(Color.DarkSeaGreen)
                mUserColorList.add(Color.Snow)
                mUserColorList.add(Color.MistyRose)
                mUserColorList.add(Color.SandyBrown)
                mUserColorList.add(Color.Plum)
                mUserColorList.add(Color.Pink)
                mUserColorList.add(Color.LavenderBlush)
                mUserColorList.add(Color.Khaki)
                mUserColorList.add(Color.Moccasin)
                mUserColorList.add(Color.Thistle)
            End If
            Return mUserColorList
        End Get
        Set(ByVal value As List(Of Color))
            mUserColorList = value
        End Set
    End Property

    Public Class UserColor
        Public Property Username As String
        Public Property UserColor As Color
    End Class

    Private Sub AddUserColor(item As ScheduleViewInfo)

        Dim idx = UniqueUserList.Count
        Dim color = UserColorList(idx)
        Dim entry = New UserColor
        entry.Username = item.AptUser
        entry.UserColor = color
        UniqueUserList.Add(entry)

    End Sub
    Public Sub DefineUserColors()

        mUniqueUserList = New List(Of UserColor)
        For Each item In ScheduleEntries
            If mUniqueUserList.Count = 0 Then
                AddUserColor(item)
            Else
                Dim results = (From row In mUniqueUserList Where row.Username = item.AptUser).ToList
                If results.Count = 0 Then
                    AddUserColor(item)
                End If
            End If
        Next

    End Sub

    ' xyzzy cytometer
    Public Sub AssignColors()

        For Each item In ScheduleEntries
            item.CellColor = (From row In UniqueUserList Where item.AptUser = row.Username Select row.UserColor).FirstOrDefault
        Next

    End Sub

    Private mUniqueUserList As List(Of UserColor)
    Public Property UniqueUserList() As List(Of UserColor)
        Get
            Return mUniqueUserList
        End Get
        Set(ByVal value As List(Of UserColor))
            mUniqueUserList = value
        End Set
    End Property

End Class
