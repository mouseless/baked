.PHONY: run build

run:
	@set -e; \
	export APP_ENV=local; \
	echo "(1) Dev"; \
	echo "(2) Local"; \
	echo ""; \
	echo "Please select 1-2: "; \
	read srv; \
	case "$$srv" in \
		1) cd .theme; npm run lint; npm run setup -- "dotenv_config_path=.env.local"; npm run dev -- --dotenv .env.local ;; \
		2) cd .theme; npm run lint; npm run setup -- "dotenv_config_path=.env.local"; npm run generate -- --dotenv .env.local; npm run local ;; \
		*) echo "Invalid selection"; exit 1 ;; \
	esac
build:
	@set -e; \
	echo "(1) Production"; \
	echo "(2) Local"; \
	echo ""; \
	echo "Please select 1-2: "; \
	read srv; \
	case "$$srv" in \
		1) export APP_ENV=production; dotenv=.env.production ;; \
		2) export APP_ENV=local; dotenv=.env.local ;; \
		*) echo "Invalid selection"; exit 1 ;; \
	esac; \
	cd .theme; \
	npm run lint; \
	npm run setup -- "dotenv_config_path=$$dotenv"; \
	npm run generate -- --dotenv "$$dotenv"
