--1. Il numero di viaggi pianificati per ogni singolo autista

Select Count(*) as NumeroViaggi,CodiceFiscaleAutista from tblViaggi
Group by CodiceFiscaleAutista