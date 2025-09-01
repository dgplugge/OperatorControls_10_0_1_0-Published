Public Class NciDivaXmlMatch

    Private mExperName = Nothing
    Public ReadOnly Property ExperName As String
        Get
            Return mExperName
        End Get
    End Property

    Private mUserList = Nothing
    Public ReadOnly Property UserList As List(Of String)
        Get
            Return mUserList
        End Get
    End Property


    Public Sub New(usr As String, lst As List(Of String))

        mExperName = usr
        mUserList = lst

    End Sub

    Private mMatchName As String = ""
    Public Property MatchName() As String
        Get
            Return mMatchName
        End Get
        Set(ByVal value As String)
            mMatchName = value
        End Set
    End Property

    Private mMatchKey As String = ""
    Public Property MatchKey() As String
        Get
            Return mMatchKey
        End Get
        Set(ByVal value As String)
            mMatchKey = value
        End Set
    End Property


    Private mMax As Integer
    Public Property Max() As Integer
        Get
            Return mMax
        End Get
        Set(ByVal value As Integer)
            mMax = value
        End Set
    End Property

    Public Sub Match()

        Max = 0
        Dim Lookingflag = True
        Dim len = ExperName.Length
        Dim pos = 0
        Dim SearchLength = 1
        Dim find = ""
        Do While Lookingflag

            Dim ItemFlag = True
            Dim cnt = 0
            Dim found = ""
            Do While ItemFlag

                Try
                    find = ExperName.Substring(pos, SearchLength)

                Catch ex As Exception

                End Try

                Dim regEx As System.Text.RegularExpressions.Regex = New System.Text.RegularExpressions.Regex(String.Format(".*{0}", find))
                Dim qry = UserList.Where(Function(item) regEx.IsMatch(item)).ToList

                If qry.Count = 0 Then
                    ItemFlag = False
                Else
                    found = qry(0).ToString
                End If
                cnt += 1
                SearchLength += 1
                If pos + SearchLength > len Then
                    ItemFlag = False
                End If

            Loop
            If SearchLength > Max Then
                Max = SearchLength
                MatchName = found
                MatchKey = ExperName.Substring(pos, SearchLength - 1)
            End If
            pos += 1
            SearchLength = 1
            If pos + SearchLength > len Then
                Lookingflag = False
            End If

        Loop


    End Sub


End Class
