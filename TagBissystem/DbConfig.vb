Imports System.IO

Module DbConfig
    Public ReadOnly DbPath As String =
        Path.Combine(Application.StartupPath, "Data", "dictionaryterms.accdb")

    Public ReadOnly ConnStr As String =
        $"Provider=Microsoft.ACE.OLEDB.16.0;Data Source={DbPath};Persist Security Info=False;"
End Module