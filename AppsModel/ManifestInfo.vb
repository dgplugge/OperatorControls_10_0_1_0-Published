Public Class ManifestInfo

    Public Sub New(path As String)

        mManifestPath = path

    End Sub

    Private mProduct = Nothing
    Public ReadOnly Property Product() As String
        Get
            If mProduct Is Nothing Then ParsePath()
            Return mProduct
        End Get
    End Property

    Private mToken = Nothing
    Public ReadOnly Property Token() As String
        Get
            If mToken Is Nothing Then ParsePath()
            Return mToken
        End Get
    End Property

    Private mManifestPath = Nothing
    Public ReadOnly Property ManifestPath() As String
        Get
            Return mManifestPath
        End Get
    End Property

    Private mValid = Nothing
    Public ReadOnly Property Valid() As Boolean
        Get
            If mValid Is Nothing Then ParsePath()
            Return mValid
        End Get
    End Property


    Private Sub ParsePath()

        Dim token = ""
        mValid = False
        Try
            Dim manXml As XDocument = XDocument.Load(ManifestPath)
            Dim prodAtt = (From row In manXml.Elements.Elements.Attributes
                           Where row.Name.LocalName = "product" Select row.Value).ToList
            If Not prodAtt.Count = 0 Then mProduct = prodAtt(0)
            Dim TokenAtt = (From row In manXml.Elements.Elements.Attributes
                            Where row.Name.LocalName = "publicKeyToken" Select row.Value).ToList
            If Not TokenAtt.Count = 0 Then mToken = TokenAtt(0)
            mValid = mProduct IsNot Nothing And mToken IsNot Nothing
        Catch ex As Exception
            mValid = False
        End Try

    End Sub


End Class
