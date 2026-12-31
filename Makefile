.PHONY: format fix install build test coverage run init fix-owners sync-pr
FILE ?= file_name
OWNER ?= $(shell whoami)
CLAUDE_USER ?= claudeuser
CLAUDE_GROUP ?= claudedev
SETUP_SCRIPT_COMMIT := 04dd5fbaad0323ebe54107fe7e9efd7e1ae12bae
SETUP_SCRIPT_REPO := https://raw.githubusercontent.com/cihandeniz/config-files
SETUP_SCRIPT_URL := $(SETUP_SCRIPT_REPO)/$(SETUP_SCRIPT_COMMIT)/claude/setup-claudedev-sandbox.sh
SETUP_SCRIPT_SHA256 := ac7d2660fb9983578fc9f1f2a8fdc059ff8d0d0a89ee99403d993e2633106540
SETUP_SCRIPT := .tmp/scripts/setup-claudedev-sandbox.sh
PR_REPO ?= mouseless/baked
BRANCH ?= $(shell git -c safe.directory='*' branch --show-current)
BRANCH_OWNER ?= $(shell git -c safe.directory='*' remote get-url origin | sed -E 's|.*[:/]([^/]+)/[^/]+$$|\1|')
PR_HEAD = $(if $(filter $(BRANCH_OWNER),$(firstword $(subst /, ,$(PR_REPO)))),$(BRANCH),$(BRANCH_OWNER):$(BRANCH))
PLAN := .tmp/PLAN.md
PLAN_BASE := .tmp/.PLAN.base.md
PLAN_REMOTE := .tmp/.PLAN.remote.md

format:
	@(cd core && dotnet format --verbosity normal)
	@(cd ui && npm run lint -- --fix)
	@(cd docs/.theme && npm run lint -- --fix)
fix:
	@if [ -n "$(FILE)" ] ; then \
		npx eslint $(subst ui/,,$(FILE)) --fix ; \
	fi
install:
	@(cd core && dotnet restore)
	@(cd core/test/Baked.Test.Load && npm i && npm ci)
	@(cd docs/.theme && npm i && npm ci)
	@(cd ui && npm i && npm ci)
	@(cd ui && npm run dev:prepare)
build:
	@(cd core && dotnet build -v d /p:GenerateArgs="--warn-for-missing-component")
	@(cd ui && npm run build)
test:
	@(cd core && dotnet test)
	@(cd ui && BUILD_SILENT=1 npm run test -- $(NPMARGS))
coverage:
	@( \
		cd core && \
		rm -rf .coverage && \
		dotnet test -c Release --coverage --coverage-output-format cobertura --coverage-settings ./test/runsettings.xml --report-trx --results-directory .coverage && \
		dotnet reportgenerator -reports:.coverage/*.cobertura.xml -targetdir:.coverage/html && \
		open .coverage/html/index.html \
	)
run:
	@echo "(1) API (Development)"
	@echo "(2) UI (Development)"
	@echo "(3) Docker (Production)"
	@echo "(4) Docs"
	@read -p "Please select 1-4: " app ; \
	case $$app in \
		1) dotnet run --project core/playground/Baked.Playground.Application /p:GenerateArgs="--warn-for-missing-component" ;; \
		2) (cd ui && npm run dev) ;; \
		3) docker compose up --build ;; \
		4) (cd docs && make run) ;; \
		*) echo "Invalid option" ;; \
	esac

# claude stuff
$(SETUP_SCRIPT): Makefile
	@mkdir -p $(dir $(SETUP_SCRIPT))
	@curl -fsSL $(SETUP_SCRIPT_URL) -o $(SETUP_SCRIPT)
	@echo "$(SETUP_SCRIPT_SHA256)  $(SETUP_SCRIPT)" | sha256sum -c - || (rm -f $(SETUP_SCRIPT) && exit 1)
	@chmod +x $(SETUP_SCRIPT)
init: $(SETUP_SCRIPT)
	@sudo $(SETUP_SCRIPT) --owner $(OWNER) --claude-user $(CLAUDE_USER) --repo $(CURDIR)
fix-owners: init
# The pull request is in $(PR_REPO). gh finds a fork's branch there as
# <owner>:<branch>, and one in $(PR_REPO) itself by its name alone.
sync-pr:
	@( \
		set -e; \
		same() { [ "$$(cat $$1 2> /dev/null)" = "$$(cat $$2 2> /dev/null)" ]; }; \
		mkdir -p .tmp; \
		gh pr view $(PR_HEAD) --repo $(PR_REPO) --json body -q .body > $(PLAN_REMOTE).raw; \
		tr -d '\r' < $(PLAN_REMOTE).raw > $(PLAN_REMOTE); \
		rm -f $(PLAN_REMOTE).raw; \
		if [ -f $(PLAN) ] && same $(PLAN) $(PLAN_REMOTE); then \
			cp $(PLAN_REMOTE) $(PLAN_BASE); echo "up to date"; \
		elif [ ! -f $(PLAN) ] || same $(PLAN) $(PLAN_BASE); then \
			cp $(PLAN_REMOTE) $(PLAN); cp $(PLAN_REMOTE) $(PLAN_BASE); echo "pulled into $(PLAN)"; \
		elif same $(PLAN_REMOTE) $(PLAN_BASE); then \
			gh api -X PATCH "repos/$(PR_REPO)/pulls/$$(gh pr view $(PR_HEAD) --repo $(PR_REPO) --json number -q .number)" -F body=@$(PLAN) --silent; cp $(PLAN) $(PLAN_BASE); echo "pushed $(PLAN)"; \
		else \
			echo "conflict: both $(PLAN) and the pr description changed"; \
			diff -u $(PLAN_REMOTE) $(PLAN) || true; \
			exit 1; \
		fi; \
		chgrp $(CLAUDE_GROUP) $(PLAN) $(PLAN_BASE) $(PLAN_REMOTE); \
		chmod g+w $(PLAN) $(PLAN_BASE) $(PLAN_REMOTE); \
	)
