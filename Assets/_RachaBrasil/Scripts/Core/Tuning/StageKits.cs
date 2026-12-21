using RachaBrasil.Data;

namespace RachaBrasil.Tuning
{
    /// <summary>Um item do kit: uma peça (ou a primeira das alternativas que serve no carro).</summary>
    public sealed class KitItem
    {
        /// <summary>IDs da peça, em ordem de preferência; todas do mesmo componente.</summary>
        public readonly string[] partIds;

        /// <summary>
        /// Qualquer peça que funcione no componente já vale (a turbina de fábrica num carro turbo, por exemplo).
        /// </summary>
        public readonly bool anyCounts;

        public KitItem(bool anyCounts, params string[] partIds)
        {
            this.anyCounts = anyCounts;
            this.partIds = partIds;
        }
    }

    /// <summary>Kit de estágio: o conjunto de peças que anda junto (o que a tabela "Precisa de" pede).</summary>
    public sealed class StageKit
    {
        public readonly string id;
        public readonly string name;
        public readonly string description;
        public readonly PartStage stage;
        public readonly KitItem[] items;

        public StageKit(string id, string name, PartStage stage, string description, params KitItem[] items)
        {
            this.id = id;
            this.name = name;
            this.stage = stage;
            this.description = description;
            this.items = items;
        }
    }

    /// <summary>
    /// Os kits de estágio da oficina. Os IDs são os do catálogo; peça que sair do catálogo é achada pelo mapa
    /// de peças antigas, e a que não for achada some do kit (o teste confere).
    /// </summary>
    public static class StageKits
    {
        private static KitItem I(params string[] ids)
        {
            return new KitItem(false, ids);
        }

        public static readonly StageKit[] All =
        {
            new StageKit("aspirado_rua", "Aspirado de Rua", PartStage.Rua,
                "O primeiro passo: comando com molas que seguram o giro, embreagem que segura o comando bravo, " +
                "suspensão e pneu para pôr no chão.",
                I("comando_272"), I("molas_reforcadas"), I("embreagem_reforcada"), I("suspensao_rosca"), I("pneu_radial")),

            new StageKit("aspirado_forte", "Aspirado Forte", PartStage.Forte,
                "Aspirado no limite, no etanol: cabeçote trabalhado, comando 284° com molas duplas, injeção programável, " +
                "bielas forjadas para a taxa alta e óleo que não foge na largada.",
                I("cabecote_valvulas_maiores"), I("comando_284"), I("molas_duplas"), I("modulo_ft300"), I("bicos_60"),
                I("bomba_alta"), I("bielas_forjadas_i"), I("carter_arrancada"), I("admissao_coletor_alta"),
                I("escape_aberto"), I("cambio_forjado"), I("pneu_radial_largo")),

            new StageKit("turbo_rua", "Turbo de Rua", PartStage.Forte,
                "A entrada no turbo, com pressão baixa: turbina de bucha, módulo com controle de pressão, combustível " +
                "para o turbo, velas frias, junta de aço, miolo forjado e embreagem que segura a força.",
                new KitItem(true, "turbina_media"), I("modulo_ft300"), I("bicos_80"), I("bomba_alta"),
                I("ignicao_velas_cabos"), I("junta_mls"), I("pistoes_forjados"), I("bielas_forjadas_i"),
                I("embreagem_ceramica"), I("blowoff_simples"), I("cambio_forjado"), I("pneu_radial_largo")),

            new StageKit("turbo_forte", "Turbo Forte", PartStage.Pista,
                "Pressão alta no radial: injeção completa com rampa dupla, bomba mecânica, bobinas individuais, " +
                "intercooler e wastegate externa, cabeçote trabalhado e embreagem deslizante.",
                new KitItem(true, "turbina_media"), I("modulo_ft600"), I("bicos_duplos_200"), I("bomba_mecanica"),
                I("ignicao_bobinas_individuais"), I("intercooler_ar_ar"), I("wastegate_38"), I("blowoff_dupla"),
                I("junta_mls"), I("pistoes_forjados"), I("bielas_forjadas_i"), I("cabecote_valvulas_maiores"),
                I("comando_284"), I("molas_duplas"), I("embreagem_multidisco"), I("cambio_forjado"),
                I("pneu_drag_radial"), I("amortecedores_esportivos"), I("paraquedas_arrancada")),

            new StageKit("turbo_pista", "Turbo de Pista", PartStage.Competicao,
                "Turbina roletada grande e o miolo de competição para segurar uns 2,3 bar: pistões 2618, bielas Pro, " +
                "virabrequim forjado, bloco encamisado, prisioneiros, cabeçote CNC e câmbio de engate rápido.",
                I("turbina_063_roletada"), I("modulo_ft600"), I("bicos_duplos_200"), I("bomba_mecanica"),
                I("ignicao_capacitiva"), I("intercooler_ar_agua"), I("wastegate_44"), I("blowoff_dupla"),
                I("pistoes_forjados_competicao"), I("bielas_forjadas_h"), I("virabrequim_forjado"),
                I("bloco_encamisado"), I("junta_mls_prisioneiros"), I("cabecote_cnc"), I("comando_296"),
                I("molas_titanio"), I("lubrificacao_externa"), I("embreagem_multidisco"), I("cambio_powershift"),
                I("diferencial_reforcado"), I("cardan_aluminio"), I("pneu_drag_radial"), I("amortecedores_arrancada"),
                I("barras_tracao"), I("paraquedas_arrancada")),

            new StageKit("miolo_topo", "Motor de Topo", PartStage.Pro,
                "As peças do topo só valem juntas: o torque do topo pede pistões Pro e bielas, virabrequim e bloco " +
                "billet; a pressão do topo pede junta com o-ring, pistões Pro, bloco e cabeçote billet. Billet só " +
                "vale nas categorias do topo e na Livre.",
                I("pistoes_forjados_pro"), I("bielas_billet"), I("virabrequim_billet"), I("bloco_billet"),
                I("junta_oring"), I("cabecote_billet"), I("carter_seco_5")),

            new StageKit("bolido", "Bólido", PartStage.Pro,
                "Tudo para o slick: turbina roletada grande, cárter seco, ignição capacitiva, câmbio de engate rápido, " +
                "embreagem Pro, suspensão drag com wheelie bar e gaiola.",
                I("turbina_grande_roletada"), I("modulo_ft600"), I("bicos_duplos_350"), I("bomba_mecanica"),
                I("ignicao_capacitiva"), I("intercooler_ar_agua"), I("wastegate_60"), I("blowoff_eletronica"),
                I("carter_seco"), I("cambio_powershift"), I("embreagem_multidisco_pro"), I("diferencial_blocado"),
                I("cardan_aluminio"), I("suspensao_drag"), I("amortecedores_arrancada"), I("barras_tracao"),
                I("pneu_slick"), I("gaiola_completa_aco"), I("paraquedas_arrancada"))
        };

        public static StageKit Get(string id)
        {
            for (int i = 0; i < All.Length; i++)
                if (All[i].id == id) return All[i];
            return null;
        }
    }
}
