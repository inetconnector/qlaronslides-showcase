Imports System
Imports VrelonSlides

Module Program
    Function Main() As Integer
        Dim ver As String = VrelonSlidesPresentation.EngineVersion
        If ver <> "1.0.0" Then Return 1

        Dim eventCount As Integer = 0
        Using pres As New VrelonSlidesPresentation()
            AddHandler pres.SlideAdding, Sub(s, e)
                                             eventCount += 1
                                             If e.Title = "BLOCKED" Then e.Cancel = True
                                         End Sub
            AddHandler pres.SlideAdded, Sub(s, e) eventCount += 1
            AddHandler pres.AfterSave, Sub(s, e) eventCount += 1

            pres.Title = "VB.NET Keynote 2026"
            pres.Author = "RenderLabels"
            Dim s1 = pres.Slides.Add("Willkommen")
            s1.AddTextBox("VrelonSlides für .NET 8 (C# & VB.NET)")
            If pres.Slides.Add("BLOCKED") IsNot Nothing Then Return 2
            If pres.Slides.Count <> 1 Then Return 3

            Dim pptx = pres.Save("pptx")
            If pptx.Length < 400 Then Return 4
            Console.WriteLine($"VBNET_OK version={ver} slides={pres.Slides.Count} events={eventCount} pptx={pptx.Length}B")
        End Using
        Return 0
    End Function
End Module
