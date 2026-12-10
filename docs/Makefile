.PHONY: run build

run:
	@set -e; \
	echo "(1) Dev"; \
	echo "(2) Local"; \
	echo ""; \
	echo "Please select 1-2: "; \
	read srv; \
	case "$$srv" in \
		1) cd .theme; npm run dev ;; \
		2) cd .theme; npm run local ;; \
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
		1) cd .theme; npm run generate:production ;; \
		2) cd .theme; npm run generate:local ;; \
		*) echo "Invalid selection"; exit 1 ;; \
	esac
