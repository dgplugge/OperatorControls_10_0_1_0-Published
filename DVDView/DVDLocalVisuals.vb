Public Class DVDLocalVisuals

    Private Shared mDefaultButton As Color
    Public Shared Property DefaultButton() As Color
        Get
            Return mDefaultButton
        End Get
        Set(value As Color)
            mDefaultButton = value
        End Set
    End Property

    Private Shared mRunning As Color = Color.MistyRose
    Public Shared ReadOnly Property Running() As Color
        Get
            Return mRunning
        End Get
    End Property

    Private Shared mFinished As Color = Color.PaleGreen
    Public Shared ReadOnly Property Finished() As Color
        Get
            Return mFinished
        End Get
    End Property

    Private Shared mAttention As Color = Color.LightYellow
    Public Shared ReadOnly Property Attention() As Color
        Get
            Return mAttention
        End Get
    End Property

    Private Shared mXXX As Color
    Public Shared ReadOnly Property XXX() As Color
        Get
            Return mXXX
        End Get
    End Property

    Private Shared mFormBG As Color = Color.LightSkyBlue
    Public Shared ReadOnly Property FormBG() As Color
        Get
            Return mFormBG
        End Get
    End Property


End Class
