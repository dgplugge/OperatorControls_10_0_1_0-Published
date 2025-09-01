Public Class CytometerList

    Public Sub New()

    End Sub

    Private mDBCytometer As IsilonDatabaseModel.IsilonDBCytometers
    Public Property DBCytometer() As IsilonDatabaseModel.IsilonDBCytometers
        Get
            Return mDBCytometer
        End Get
        Set(ByVal value As IsilonDatabaseModel.IsilonDBCytometers)
            mDBCytometer = value
        End Set
    End Property


    Private mCytometerList = Nothing
    Public ReadOnly Property CytometerList() As List(Of String)
        Get
            If mCytometerList Is Nothing Then

                DBCytometer = New IsilonDatabaseModel.IsilonDBCytometers()

                mCytometerList = New List(Of String)
                For Each cyt As DBTableClasses.CytometerInfo In DBCytometer.CytometerNameList
                    mCytometerList.add(cyt.CytometerName)
                Next

            End If
            Return mCytometerList
        End Get
    End Property



End Class
