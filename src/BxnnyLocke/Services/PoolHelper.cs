using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Text;

namespace BxnnyLocke
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Diagnostics;
    using Newtonsoft.Json;
    using PKHeX.Core;

    public static class PoolHelper
    {
        private static readonly Random random = new Random();
        private const int TIER_MINIMO = 1;
        private const int TIER_MAXIMO = 5;

        private static readonly HashSet<int> POKEMON_BANEADOS = new HashSet<int>
{
    150,
    249, 250,
    287, 288, 289, 382, 383, 384, 386,
    483, 484, 486, 487, 493,
    643, 644, 646,
    716, 717, 720,
    789, 790, 791, 792, 800, 801, 807
};
        private static int[] GetLimitePorRol(string rol)
        {
            switch (rol)
            {
                case "monotype_agua":
                    return new int[] {
                        7, 8, 9, 54, 55, 60, 61, 62, 72, 73, 79, 80, 86, 87, 90,
                        91, 98, 99, 116, 117, 118, 119, 120, 121, 129, 130, 131,
                        134, 138, 139, 140, 141, 158, 159, 160, 170, 171, 183, 184,
                        186, 194, 195, 199, 211, 222, 223, 224, 226, 230, 245, 258
                        , 259, 260, 270, 271, 272, 278, 279, 283, 318, 319, 320, 321
                        , 339, 340, 341, 342, 349, 350, 363, 364, 365, 366, 367, 368,
                        369, 370, 393, 394, 395, 400, 418, 419, 422, 423, 456, 457, 458,
                        480, 481, 482, 489, 490, 501, 502, 503, 515, 516, 535, 536, 537,
                        550, 564, 565, 580, 581, 592, 593, 594, 647, 656, 657, 658, 688,
                        689, 690, 692, 693, 721, 728, 729, 730, 746, 747, 748, 751, 752,
                        767, 768, 771, 772, 773, 779, 788
                    };
                case "monotype_normal":
                    return new int[] {
                        16, 17, 18, 19, 20, 21, 22, 39, 40, 52, 53, 83, 84, 85, 108, 113,
                        115, 128, 132, 133, 137, 143, 151, 161, 162, 163, 164, 174, 190,
                        203, 206, 216, 217, 233, 234, 235, 241, 242, 263, 264, 276, 277,
                        287, 288, 289, 293, 294, 295, 298, 300, 301, 327, 333, 335, 351,
                        352, 377, 396, 397, 398, 399, 400, 424, 427, 428, 431, 432, 440,
                        441, 446, 463, 474, 504, 505, 506, 507, 508, 519, 520, 521, 531,
                        572, 573, 585, 586, 626, 627, 628, 638, 639, 640, 647, 648, 659,
                        660, 661, 667, 668, 676, 694, 695, 731, 732, 733, 734, 735, 759,
                        760, 765, 772, 773, 775, 780
                    };
                case "monotype_bicho":
                    return new int[] {
                        10, 11, 12, 13, 14, 15, 46, 47, 48, 49, 123, 127, 151, 165, 166,
                        167, 168, 193, 204, 205, 212, 213, 214, 265, 266, 267, 268, 269,
                        283, 284, 290, 291, 292, 313, 314, 347, 348, 401, 402, 412, 413,
                        414, 415, 416, 451, 492, 469, 540, 541, 542, 543, 544, 545, 557,
                        558, 588, 589, 595, 596, 616, 617, 632, 636, 637, 649, 664, 665,
                        666, 736, 737, 738, 742, 743, 751, 752, 767, 768, 772, 773, 794,
                        795
                    };
                case "monotype_psiquico":
                    return new int[] {
                        63, 64, 65, 79, 80, 96, 97, 102, 103, 121, 122, 124, 151, 177,
                        178, 196, 199, 201, 202, 203, 238, 249, 251, 280, 281, 282, 307,
                        308, 325, 326, 337, 338, 343, 344, 358, 360, 374, 375, 376, 380,
                        381, 385, 386, 433, 436, 437, 439, 475, 480, 481, 482, 488, 494,
                        517, 518, 527, 528, 561, 574, 575, 576, 577, 578, 579, 605, 606,
                        648, 655, 677, 678, 686, 687, 765, 779, 786, 800
                    };
                case "monotype_volador":
                    return new int[] {
                        6, 12, 16, 17, 18, 21, 22, 41, 42, 83, 84, 85, 123, 130, 142, 144,
                        145, 146, 149, 163, 164, 165, 166, 169, 176, 177, 178, 187, 188, 189,
                        193, 198, 207, 225, 226, 227, 267, 276, 277, 278, 279, 284, 291, 333,
                        334, 357, 373, 396, 397, 398, 414, 415, 416, 425, 426, 430, 441,
                        458, 468, 469, 472, 519, 520, 521, 527, 528, 561, 566, 567, 580, 581,
                        587, 627, 628, 629, 630, 641, 642, 645, 661, 662, 663, 666, 701, 714,
                        715, 717, 722, 723, 731, 732, 733, 741, 774, 797
                    };
                case "tematico_alto_mando":
                    return new int[] {
                        1, 2, 3, 4, 5, 6, 7, 8, 9, 16, 17, 18, 27, 28, 37, 38, 58, 59, 63,
                        64, 65, 72, 73, 81, 82, 90, 91, 102, 103, 111, 112, 129, 130, 131,
                        133, 134, 135, 136, 137, 142, 143, 147, 148, 149, 175, 176, 196, 197,
                        227, 233, 270, 271, 272, 280, 281, 282, 304, 305, 306, 315, 320, 321,
                        339, 340, 343, 344, 345, 346, 347, 348, 349, 350, 374, 375, 376, 377,
                        378, 379, 380, 381, 406, 407, 422, 423, 442, 443, 444, 445, 446, 447,
                        448, 462, 464, 468, 470, 471, 474, 475, 491, 494, 582, 583, 584, 588,
                        589, 610, 611, 612, 616, 617, 621, 626, 627, 628, 633, 634, 635, 636,
                        637, 696, 697, 698, 699, 700, 701, 704, 705, 706, 710, 711, 722, 723,
                        724, 725, 726, 727, 728, 729, 730, 744, 745, 772, 773, 785, 803, 804

                    };
                case "tematico_villanos":
                    return new int[] {
                        19, 20, 23, 24, 29, 30, 31, 32, 33, 34, 41, 42, 48, 49, 50, 51, 52,
                        53, 60, 61, 62, 66, 67, 68, 72, 73, 81, 82, 88, 89, 95, 109, 110, 111,
                        112, 115, 120, 121, 123, 129, 130, 138, 139, 140, 141, 144, 145, 146,
                        167, 168, 169, 170, 171, 186, 198, 208, 212, 214, 215, 228, 229, 243,
                        244, 245, 261, 262, 283, 284, 302, 318, 319, 320, 321, 322, 323, 341,
                        342, 343, 344, 353, 354, 363, 364, 365, 430, 451, 452, 453, 454, 461,
                        464, 480, 481, 482, 491, 509, 510, 519, 520, 521, 525, 526, 527, 528,
                        532, 533, 534, 535, 536, 537, 543, 544, 545, 551, 552, 553, 554, 555,
                        559, 560, 561, 562, 563, 568, 569, 570, 571, 595, 596, 597, 598, 599,
                        600, 601, 602, 603, 604, 619, 620, 621, 626, 633, 634, 635, 649, 667,
                        668, 669, 670, 671, 692, 693, 714, 715, 734, 735, 757, 758, 767, 768,
                        772, 773, 793
                    };
                case "tematico_ash":
                    return new int[] {
                        1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 16, 17, 18, 25, 56, 57, 83, 89,
                        92, 93, 94, 98, 99, 122, 128, 131, 143, 147, 148, 149, 152, 153, 154,
                        155, 156, 157, 158, 159, 160, 163, 164, 172, 190, 207, 214, 231, 232,
                        252, 253, 254, 276, 277, 324, 341, 342, 361, 362, 387, 380, 388, 389,
                        390, 391, 392, 396, 397, 398, 418, 419, 424, 439, 443, 444, 445, 446,
                        447, 448, 472, 478, 482, 495, 496, 497, 498, 499, 500, 501, 502, 503,
                        519, 520, 521, 524, 525, 526, 527, 535, 536, 537, 540, 541, 542, 551,
                        552, 553, 559, 560, 656, 657, 658, 661, 662, 663, 648, 701, 704, 705,
                        706, 714, 715, 722, 723, 724, 725, 726, 727, 744, 745, 794, 795, 796,
                        797, 799,  803, 804, 805
                    };
                case "tematico_feos":
                    return new int[] {
                        1, 2, 3, 19, 20, 21, 22, 46, 47, 69, 70, 71, 72, 73, 74, 75, 76, 84,
                        85, 88, 89, 90, 91, 106, 109, 110, 127, 138, 139, 177, 178, 191, 192,
                        204, 205, 206, 211, 218, 219, 223, 224, 265, 268, 269, 273, 274, 275,
                        293, 294, 295, 296, 297, 299, 302, 304, 305, 306, 316, 317, 325, 326,
                        343, 344, 345, 346, 347, 348, 366, 367, 369, 377, 378, 379, 387, 388,
                        389, 410, 411, 412, 413, 414, 431, 432, 434, 435, 436, 437, 442, 455,
                        459, 460, 476, 485, 498, 499, 500, 504, 505, 511, 512, 513, 514, 527,
                        528, 532, 533, 534, 535, 536, 537, 538, 539, 554, 555, 561, 566, 567,
                        568, 569, 597, 598, 599, 600, 601, 602, 603, 604, 605, 606, 618, 626,
                        629, 630, 631, 632, 633, 634, 635, 639, 641, 642, 645, 650, 651, 652,
                        659, 660, 682, 683, 686, 687, 688, 689, 690, 691, 704, 705, 706, 710,
                        711, 712, 713, 721, 734, 735, 739, 740, 746, 747, 748, 749, 750, 765,
                        767, 768, 769, 770, 779, 780, 787, 794, 796, 797, 798, 799, 805, 806
                    };

                default:
                    return new int[0];
            }
        }

        public static bool checkValidezEquipo(VistaPrograma main)
        {
#if DEBUG
            return true;
#endif
            string rol = main.Puntos.rol;
            SAV7USUM save = main.getSave();
            int[] limite = GetLimitePorRol(rol);

            if (limite.Length == 0)
                return true;

            var pokemonEnEquipo = new List<PKM>();

            for (int i = 0; i < 6; i++)
            {
                var pk = save.GetPartySlotAtIndex(i);
                if (pk == null || pk.Species == 0)
                    continue;

                pokemonEnEquipo.Add(pk);
            }

            for (int i = 0; i < save.BoxesUnlocked; i++)
            {
                for (int j = 0; j < 30; j++)
                {
                    var pk = save.GetBoxSlotAtIndex(i, j);
                    if (pk == null || pk.Species == 0)
                        continue;

                    pokemonEnEquipo.Add(pk);
                }
            }

            foreach (var pk in pokemonEnEquipo)
            {
                if (limite.Contains(pk.Species) || pk.IsShiny)
                    continue;

                if (pokemonEnEquipo.Count == 1 && main.Puntos.tiradas_wondertrade <= 0)
                {
                    main.SavePuntos();
                    main.LoadPuntos();

                    main.Puntos.tiradas_wondertrade++;

                    main.SavePuntos();
                    main.UpdatePuntos();

                    MostrarMensajeInvalidoUltimoPokemon(pk);
                    return false;
                }

                MostrarMensajeInvalido(pk);
                return false;
            }

            return true;
        }

        private static void MostrarMensajeInvalido(PKM pk)
        {
            string nombre = GameInfo.Strings.Species[pk.Species];

            MessageBox.Show(
                $"Equipo pokemon no valido, no se pueden obtener nuevos pokemon.\n" +
                $"El pokemon {nombre} es invalido para tu rol.\n" +
                $"Liberalo o usa wondertrade.",
                "Equipo invalido",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private static void MostrarMensajeInvalidoUltimoPokemon(PKM pk)
        {
            string nombre = GameInfo.Strings.Species[pk.Species];

            MessageBox.Show(
                $"Equipo pokemon no valido, no se pueden obtener nuevos pokemon.\n" +
                $"El pokemon {nombre} es invalido para tu rol.\n" +
                $"Como es tu ultimo pokemon se te ha dado una tirada de wondertrade.",
                "Equipo invalido",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private static string[] GetPoolLineas(int tier)
        {
            string resourceName = "BxnnyLocke.Resources.gachaPools.pool_" + tier + ".txt";

            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
            {
                if (stream == null)
                    return new string[0]; // ese tier no existe como recurso

                using (StreamReader reader = new StreamReader(stream))
                {
                    return reader.ReadToEnd()
                        .Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                }
            }
        }

        private static string[] FiltrarLineasPorLimite(string[] lineas, int[] limite)
        {
            if (limite == null || limite.Length == 0)
                return lineas;

            var resultado = new List<string>();

            foreach (var linea in lineas)
            {
                string json = linea.Trim().TrimEnd(',', ';');

                if (string.IsNullOrWhiteSpace(json))
                    continue;

                int[][] evoLine;
                try
                {
                    evoLine = JsonConvert.DeserializeObject<int[][]>(json);
                }
                catch (JsonReaderException ex)
                {
                    Debug.WriteLine($"[PoolHelper] Línea inválida ignorada: '{linea}' -> {ex.Message}");
                    continue;
                }

                if (evoLine == null || evoLine.Length == 0)
                    continue;

                var especiesLinea = evoLine.SelectMany(rama => rama).ToArray();

                if (especiesLinea.Any(id => POKEMON_BANEADOS.Contains(id)))
                    continue;

                if (especiesLinea.Any(id => limite.Contains(id)))
                    resultado.Add(linea);
            }

            return resultado.ToArray();
        }

        public static string[] ObtenerPoolFiltrada(int tierOriginal, string rol)
        {
            int[] limite = GetLimitePorRol(rol);

            // 1. Intentar bajando desde tierOriginal hasta el mínimo
            for (int tier = tierOriginal; tier >= TIER_MINIMO; tier--)
            {
                string[] lineasPool = GetPoolLineas(tier);
                if (lineasPool.Length == 0) continue;

                string[] filtradas = FiltrarLineasPorLimite(lineasPool, limite);

                if (filtradas.Length > 0)
                {
                    Debug.WriteLine($"Pool válido en tier {tier} (bajando desde {tierOriginal}) para rol '{rol}'");
                    return filtradas;
                }
            }

            // 2. Si no hubo suerte bajando, subir desde tierOriginal+1 hasta el máximo
            for (int tier = tierOriginal + 1; tier <= TIER_MAXIMO; tier++)
            {
                string[] lineasPool = GetPoolLineas(tier);
                if (lineasPool.Length == 0) continue;

                string[] filtradas = FiltrarLineasPorLimite(lineasPool, limite);
                if (filtradas.Length > 0)
                {
                    Debug.WriteLine($"Pool válido en tier {tier} (subiendo desde {tierOriginal}) para rol '{rol}'");
                    return filtradas;
                }
            }

            // 3. Nada encontrado en ningún tier
            Debug.WriteLine($"No se encontró ningún pool válido para rol '{rol}' en ningún tier.");
            return new string[0];
        }

        public static int ObtenerSpeciesWondertrade(int originalSpecies, string rol,
                int varianzaInicial = 10, int incremento = 5, int varianzaMaxima = 100, int minCandidatos = 1)
        {
            int[] allBST = CargarBST();

            if (originalSpecies < 1 || originalSpecies > allBST.Length)
                return 1;

            int originalBST = allBST[originalSpecies - 1];

            // -8%  +10%
            originalBST = originalBST + originalBST / 100;
            varianzaInicial -= 1;
            // ---------

            int resultado = BuscarSpeciesPorBST(
                allBST, originalBST, rol,
                originalSpecies,
                varianzaInicial, incremento, varianzaMaxima, minCandidatos);

            return resultado != -1 ? resultado : originalSpecies;
        }

        public static int ObtenerSpeciesBSTSimilar(int originalBST, string rol,
            int varianzaInicial = 10, int incremento = 5, int varianzaMaxima = 100, int minCandidatos = 1)
        {
            int[] allBST = CargarBST();

            return BuscarSpeciesPorBST(
                allBST, originalBST, rol,
                -1,
                varianzaInicial, incremento, varianzaMaxima, minCandidatos);
        }

        private static int BuscarSpeciesPorBST(int[] allBST, int originalBST, string rol,
            int speciesExcluida, int varianzaInicial, int incremento, int varianzaMaxima, int minCandidatos)
        {
            int[] limite = GetLimitePorRol(rol);

            int porcentajeVarianza = varianzaInicial;

            while (porcentajeVarianza <= varianzaMaxima)
            {
                double margen = originalBST * (porcentajeVarianza / 100.0);

                int[] candidatos = FiltrarCandidatos(allBST, originalBST, margen, limite, speciesExcluida, true);

                if (candidatos.Length >= minCandidatos)
                    return candidatos[random.Next(candidatos.Length)];

                porcentajeVarianza += incremento;
            }

            double margenFinal = originalBST * (varianzaMaxima / 100.0);
            int[] candidatosSinLimite = FiltrarCandidatos(allBST, originalBST, margenFinal, limite, speciesExcluida, false);

            if (candidatosSinLimite.Length > 0)
                return candidatosSinLimite[random.Next(candidatosSinLimite.Length)];

            return -1;
        }

        public static int[] ObtenerBSTPorRol(string rol)
        {
            int[] allBST = CargarBST();
            int[] limite = GetLimitePorRol(rol);

            if (limite.Length == 0)
                return allBST;

            return limite
                .Where(species =>
                species >= 1 &&
                species <= allBST.Length)
                .Select(species => allBST[species - 1])
                .ToArray();
        }

        private static int[] FiltrarCandidatos(int[] allBST, int originalBST, double margen,
            int[] limite, int speciesExcluida, bool respetarLimite)
        {
            return Enumerable.Range(1, allBST.Length)
                .Where(species =>
                    (!respetarLimite || limite.Length == 0 || limite.Contains(species)) &&
                    !POKEMON_BANEADOS.Contains(species) &&
                    allBST[species - 1] > (originalBST - margen) &&
                    allBST[species - 1] < (originalBST + margen) &&
                    species != speciesExcluida)
                .ToArray();
        }

        private static int[] CargarBST()
        {
            return Properties.Resources.BST
                .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray();
        }

        // Overload de conveniencia: recibe el objeto Main y extrae el rol solo
        public static string[] ObtenerPoolFiltrada(int tierOriginal, VistaPrograma main)
        {
            string rol = main.Puntos.rol;
            return ObtenerPoolFiltrada(tierOriginal, rol);
        }
    }
}
