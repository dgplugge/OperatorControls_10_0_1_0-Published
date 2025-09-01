Public Class DivaRestoreUniqueName

    Private mCytometer As String = ""
    Public Property Cytometer() As String
        Get
            Return mCytometer
        End Get
        Set(ByVal value As String)
            mCytometer = value
        End Set
    End Property

    Private mExperDate As String = ""
    Public Property ExperDate() As String
        Get
            Return mExperDate
        End Get
        Set(ByVal value As String)
            mExperDate = value
        End Set
    End Property

    Private mExperTime As String = ""
    Public Property ExperTime() As String
        Get
            Return mExperTime
        End Get
        Set(ByVal value As String)
            mExperTime = value
        End Set
    End Property

    Private mNciUser As String = ""
    Public Property NciUser() As String
        Get
            Return mNciUser
        End Get
        Set(ByVal value As String)
            mNciUser = value
        End Set
    End Property

    Private mExperName As String = ""
    Public Property ExperName() As String
        Get
            Return mExperName
        End Get
        Set(ByVal value As String)
            mExperName = value
        End Set
    End Property

    Private mExperRun As String = ""
    Public Property ExperRun() As String
        Get
            Return mExperRun
        End Get
        Set(ByVal value As String)
            mExperRun = value
        End Set
    End Property

    Private mExperElement As XElement
    Public ReadOnly Property ExperElement() As XElement
        Get
            Return mExperElement
        End Get
    End Property

    Private mValidDiva As Boolean = False
    Public ReadOnly Property ValidDiva() As Boolean
        Get
            Return mValidDiva
        End Get
    End Property

    Private mParseError As Boolean = False
    Public ReadOnly Property ParseError() As Boolean
        Get
            Return mParseError
        End Get
    End Property

    Private mUniqueExperName As String = ""
    Public ReadOnly Property UniqueExperName() As String
        Get
            Return mUniqueExperName
        End Get
    End Property

    Private Sub ExtractElements()

        mValidDiva = False

        Dim queryssn = From n In ExperElement.Elements("specimen").Elements("tube").Elements("data_instrument_serial_number") Select n
        Try
            For Each r In queryssn
                mCytometer = r.Value
                mValidDiva = True
                Exit For
            Next

            If Not mValidDiva Then
                Dim query1 = From n In ExperElement.Descendants("keywords").Elements.Attributes("name") Where n.Value = "SERIAL NUMBER" Select n.Parent
                For Each r In query1
                    mCytometer = r.Element("value").Value
                    Exit For
                Next
            End If

        Catch ex As Exception
            mParseError = False

        End Try

        Try
            Dim query2 = From n In ExperElement.Attributes("name") Select n
            For Each r In query2
                mNciUser = r.Value
                Exit For
            Next

        Catch ex As Exception
            mParseError = False

        End Try


        Try
            Dim query3 = From n In ExperElement.Descendants("date") Select n
            For Each r In query3
                mExperDate = Format(Convert.ToDateTime((r.Value)), "yyyyMMdd")
                mExperTime = Format(Convert.ToDateTime((r.Value)), "hhmm")
                Exit For
            Next

        Catch ex As Exception
            mParseError = False

        End Try

        Try
            Dim query4 = From n In ExperElement.Descendants("specimen").Attributes("name") Select n
            For Each r In query4
                mExperRun = r.Value
                Exit For
            Next
        Catch ex As Exception
            mParseError = False

        End Try

        Try
            If ValidDiva And Not ParseError Then
                mUniqueExperName = String.Format("{0}_{1}_{2}_{3}_{4}", Cytometer, ExperDate, ExperTime, NciUser, ExperRun)
            End If
        Catch ex As Exception

        End Try



    End Sub

    Public Sub New(item As XElement)

        mExperElement = item
        ExtractElements()

    End Sub

End Class
