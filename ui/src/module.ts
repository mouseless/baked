import { addComponentsDir, addImportsDir, addPlugin, addVitePlugin, createResolver, defineNuxtModule } from "@nuxt/kit";
import type { NuxtI18nOptions } from "@nuxtjs/i18n";
import tailwindcss from "@tailwindcss/vite";
import { pathToFileURL } from "url";
import { join } from "path";

export interface ModuleOptions {
  apiBaseURL: String,
  components?: Components,
  composables: Composables,
  plugins?: Plugins,
  primevue: PrimeVueOptions,
  i18n: NuxtI18nOptions
}

export interface Components {
  Page?: PageOptions,
  NavLink?: NavLinkOptions,
  InputMoney?: InputMoneyOptions
}

export interface PageOptions {
  title?: String
}

export interface NavLinkOptions {
  timeouts?: {
    show?: {
      initial?: number,
      consequent?: number
    },
    hide?: number
  }
}

export interface InputMoneyOptions {
  icon?: String
}

export interface PrimeVueOptions {
  theme: any,
  locale?: any
}

export interface Composables {
  useBreakpoints?: UseBreakpointsOptions,
  useDataFetcher: UseDataFetcherOptions,
  useFormat?: UseFormatOptions
}

export interface Plugins {
  cacheApplication?: CacheOptions,
  cacheUser?: CacheOptions
}

export interface CacheOptions {
  expirationInMinutes: any
}

export interface UseDataFetcherOptions {
  retry?: RetryOptions | Boolean
}

export interface RetryOptions {
  maxRetry?: Number,
  delay?: Number
}

export interface UseFormatOptions {
  currency?: String
}

export interface UseBreakpointsOptions {
  screens?: ScreenOptions
}

export interface ScreenOptions {
  [key: string]: string;
}

const metaUrlResolver = createResolver(import.meta.url);

export default defineNuxtModule<ModuleOptions>({
  meta: {
    name: "@mouseless/baked",
    configKey: "baked"
  },
  defaults: { },
  moduleDependencies: {
    "@nuxtjs/i18n": {
      version: "10.8.0",
      defaults: {
        strategy: "no_prefix",
        detectBrowserLanguage: {
          useCookie: true,
          cookieKey: "i18n_cookie"
        }
      }
    }
  },
  onInstall() {
    // TODO create required project files, e.g., app.vue
  },
  onUpgrade() {
    // Place any update related script here
  },
  // this setup runs after `defineNuxtConfig` so it should set default values
  // carefully.
  async setup(_options, _nuxt) {
    if(process.env.npm_lifecycle_script?.includes("nuxt-module-build")) { return; }

    const resolver: any = {
      metaUrl: metaUrlResolver,
      rootDir: createResolver(_nuxt.options.rootDir)
    };

    const appJsonPath = pathToFileURL(resolver.rootDir.resolve("./.baked/app.json"));
    const app = (await import(appJsonPath.href, { with: { type: "json" } })).default;

    _options.composables.useBreakpoints ||= {};
    _options.composables.useBreakpoints.screens ||= {
      "2xs": "340px",
      "xs": "480px",
      "sm": "640px",
      "md": "768px",
      "lg": "1024px",
      "xl": "1280px",
      "2xl": "1536px",
      "3xl": "1920px"
    };

    _options.components ||= {};
    _options.components.InputMoney ||= {};
    _options.components.InputMoney.icon ||= "pi-dollar";

    // passing module's options to runtime config for further access
    _nuxt.options.runtimeConfig.public.error = app?.error;
    _nuxt.options.runtimeConfig.public.inlineError = app?.inlineError;
    _nuxt.options.runtimeConfig.public.primevue = _options.primevue;
    _nuxt.options.runtimeConfig.public.components = _options.components;
    _nuxt.options.runtimeConfig.public.composables = _options.composables;
    _nuxt.options.runtimeConfig.public.apiBaseURL = _options.apiBaseURL;

    // by pushing instead of setting, it allows custom css
    _nuxt.options.css.push("primeicons/primeicons.css");
    _nuxt.options.css.push(resolver.metaUrl.resolve("./runtime/assets/theme.css"));
    _nuxt.options.css.push(resolver.metaUrl.resolve("./runtime/assets/components.css"));

    _nuxt.options.vite.resolve ||= {};
    _nuxt.options.vite.resolve.alias ||= {};
    (_nuxt.options.vite.resolve.alias as Record<string, string>)["@mouseless/baked/theme"] = resolver.metaUrl.resolve("./runtime/assets/theme.css");

    // below settings cannot be overriden
    _nuxt.options.devtools = { enabled: false };
    _nuxt.options.experimental.payloadExtraction = false;
    _nuxt.options.features.inlineStyles = false;
    _nuxt.options.pages = true;
    _nuxt.options.ssr = false;

    // default dirs
    addComponentsDir({ path: resolver.metaUrl.resolve("./runtime/components") });
    addImportsDir(resolver.metaUrl.resolve("./runtime/composables"));
    addImportsDir(resolver.metaUrl.resolve("./runtime/utils"));

    // plugins that comes through the app descriptor
    for(const plugin of app?.plugins ?? []) {
      _nuxt.options.runtimeConfig.public[plugin.name] = plugin;
      addPlugin(resolver[camelize(plugin.resolver ?? "MetaUrl")].resolve(join(plugin.basePath, plugin.name)));
    }

    // default plugins (last add, first run)
    addPlugin(resolver.metaUrl.resolve("./runtime/plugins/mutex"));
    addPlugin(resolver.metaUrl.resolve("./runtime/plugins/toast"));
    addPlugin(resolver.metaUrl.resolve("./runtime/plugins/confirmation"));
    addPlugin(resolver.metaUrl.resolve("./runtime/plugins/trailingSlash"));
    addPlugin(resolver.metaUrl.resolve("./runtime/plugins/baked"));
    addPlugin(resolver.metaUrl.resolve("./runtime/plugins/primeVue"));
    addPlugin(resolver.metaUrl.resolve("./runtime/plugins/fetch"), {});

    // tailwind engine
    addVitePlugin(tailwindcss());

    // module overrides
    _nuxt.options.vite.optimizeDeps ||= {};
    _nuxt.options.vite.optimizeDeps.noDiscovery = true;

    _nuxt.options.i18n = {
      vueI18n: resolver.rootDir.resolve("./i18n.config.ts"),
      langDir: resolver.rootDir.resolve("./"),
      locales: app?.i18n?.supportedLanguages?.map((i: any) => {
        const files = [
          resolver.rootDir.resolve(`./.baked/locale.${i.code}.json`),
          resolver.rootDir.resolve(`./locales/locale.${i.code}.json`)
        ];

        return {
          code: i.code,
          name: i.name,
          files
        };
      }),
      defaultLocale: app?.i18n?.defaultLanguage?.code
    };
  }
});

function camelize(str: string): string {
  if(!str) { return str; }

  return `${str.charAt(0).toLowerCase()}${str.slice(1)}`;
}
