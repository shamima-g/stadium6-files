<template>
	<DefaultTemplate v-bind="$props">
	<StackLayout>
<StadiumButton
	:ref="`Page2_Button`"
	:control-id="`Page2_Button`"
	:text="ButtonText"
	:tooltip="ButtonToolTip"
	:visible="ButtonVisible"
	:hasClickEvent="true"
	:classes="ButtonClasses"
	@click="
	(doneCallback) =>
		executeEvent({
			handler: () => Button_46Click(),
			eventId: 'b116b2a4-f98e-4723-98bc-045657cb73a7',
			doneCallback,
			controlIdsToValidate: []
		})
"
/>
</StackLayout>
<StackLayout>
<StadiumDataGrid
	:ref="`Page2_DataGrid`"
	:control-id="`Page2_DataGrid`"
	:searchTerm="DataGridSearchTerm"
	:allowExport="DataGridAllowExport"
	:displaySearchBar="DataGridDisplaySearchBar"
	:columnDefinitions="DataGridColumnDefinitions"
	:data="DataGridData"
	:hasSelectableData="DataGridHasSelectableData"
	:selectedPage="{ Page:DataGridSelectedPage, Timestamp:Date.now() }"
	:visible="DataGridVisible"
	:class="DataGridClasses"
	@update:searchTerm="newSearchTerm => (DataGridSearchTerm = newSearchTerm)"
	@update:selectedData="newSelectedData => (DataGridSelectedData = newSelectedData)"
	@update:selectedPage="newSelectedPage => (DataGridSelectedPage = newSelectedPage)"
	
/>
</StackLayout>
</DefaultTemplate>
</template>

<script>
	import DefaultTemplate from '@/views/templates/DefaultTemplate.vue';
	import StackLayout from '@/components/StackLayout.vue';
	import StadiumButton from '@/components/controls/StadiumButton.vue';
	import StadiumDataGrid from '@/components/controls/StadiumDataGrid/StadiumDataGrid.vue';
	import navigation from '@/utils/navigation.js';
	import { isEqual } from 'lodash';
	import { mapActions } from 'pinia';
	import { useApplicationStore } from '@/stores/application.js';
	import { useEventsStore } from '@/stores/events.js';
	import { useSessionVariablesStore } from '@/stores/session-variables.js';
	import { useValidationsStore } from '@/stores/validations.js';
	import { useMessageBoxStore } from '@/stores/message-box.js';
	import * as types from '@/types/types.js';
	import typesHelper from '@/types/types-helper.js';
	import typeResolver from '@/utils/type-resolver.js';
	import fileHandler from '@/utils/file-handler.js';
	import consoleLogGroupHelper from '@/utils/console-log-group-helper.js';
	import expressionHelper from '@/utils/expression-helper.js';
	import errorHandling from '@/utils/error-handling.js';
	import dayjs from 'dayjs';
	import * as signalR from '@microsoft/signalr';

	export default {
		name: 'Page2',

		inject: ['$http', '$notification', '$debugLogger', '$globalScripts'],

		components: {
			DefaultTemplate,
			StackLayout,
			StadiumButton,
			StadiumDataGrid
		},

		props: {
			settings: Object,
			loggedInUser: Object
		},

		data() {
			return {
				ButtonClasses: errorHandling.invoke(() => ('control-container button-container')),
				ButtonText: errorHandling.invoke(() => (typeResolver.toString('click me'))),
				ButtonToolTip: errorHandling.invoke(() => (typeResolver.toString(undefined))),
				ButtonVisible: errorHandling.invoke(() => (typeResolver.toBoolean(true))),
				DataGridClasses: errorHandling.invoke(() => ('control-container data-grid-container')),
				DataGridSearchTerm: null,
				DataGridData: null,
				DataGridSelectedData: null,
				DataGridAllowExport: errorHandling.invoke(() => (true)),
				DataGridDisplaySearchBar: errorHandling.invoke(() => (true)),
				DataGridHasSelectableData: errorHandling.invoke(() => (true)),
				DataGridSelectedPage: 1,
				DataGridVisible: errorHandling.invoke(() => (typeResolver.toBoolean(true))),
				DataGridColumnDefinitions: [
	{
	name: errorHandling.invoke(() => ('BusinessEntityID')),
	classes: errorHandling.invoke(() => ('')),
	headerText: errorHandling.invoke(() => (typeResolver.toString('Business Entity ID'))),
	hasClickEvent: false,
	visible: errorHandling.invoke(() => (true)),
	staticText: null,
	cellDisplay: errorHandling.invoke(() => ('default')),
	cellAlignment: errorHandling.invoke(() => ('left'))
},
{
	name: errorHandling.invoke(() => ('PersonType')),
	classes: errorHandling.invoke(() => ('')),
	headerText: errorHandling.invoke(() => (typeResolver.toString('Person Type'))),
	hasClickEvent: false,
	visible: errorHandling.invoke(() => (true)),
	staticText: null,
	cellDisplay: errorHandling.invoke(() => ('default')),
	cellAlignment: errorHandling.invoke(() => ('left'))
},
{
	name: errorHandling.invoke(() => ('NameStyle')),
	classes: errorHandling.invoke(() => ('')),
	headerText: errorHandling.invoke(() => (typeResolver.toString('Name Style'))),
	hasClickEvent: false,
	visible: errorHandling.invoke(() => (true)),
	staticText: null,
	cellDisplay: errorHandling.invoke(() => ('default')),
	cellAlignment: errorHandling.invoke(() => ('left'))
},
{
	name: errorHandling.invoke(() => ('Title')),
	classes: errorHandling.invoke(() => ('')),
	headerText: errorHandling.invoke(() => (typeResolver.toString('Title'))),
	hasClickEvent: false,
	visible: errorHandling.invoke(() => (true)),
	staticText: null,
	cellDisplay: errorHandling.invoke(() => ('default')),
	cellAlignment: errorHandling.invoke(() => ('left'))
},
{
	name: errorHandling.invoke(() => ('FirstName')),
	classes: errorHandling.invoke(() => ('')),
	headerText: errorHandling.invoke(() => (typeResolver.toString('First Name'))),
	hasClickEvent: false,
	visible: errorHandling.invoke(() => (true)),
	staticText: null,
	cellDisplay: errorHandling.invoke(() => ('default')),
	cellAlignment: errorHandling.invoke(() => ('left'))
},
{
	name: errorHandling.invoke(() => ('MiddleName')),
	classes: errorHandling.invoke(() => ('')),
	headerText: errorHandling.invoke(() => (typeResolver.toString('Middle Name'))),
	hasClickEvent: false,
	visible: errorHandling.invoke(() => (true)),
	staticText: null,
	cellDisplay: errorHandling.invoke(() => ('default')),
	cellAlignment: errorHandling.invoke(() => ('left'))
},
{
	name: errorHandling.invoke(() => ('LastName')),
	classes: errorHandling.invoke(() => ('')),
	headerText: errorHandling.invoke(() => (typeResolver.toString('Last Name'))),
	hasClickEvent: false,
	visible: errorHandling.invoke(() => (true)),
	staticText: null,
	cellDisplay: errorHandling.invoke(() => ('default')),
	cellAlignment: errorHandling.invoke(() => ('left'))
},
{
	name: errorHandling.invoke(() => ('Suffix')),
	classes: errorHandling.invoke(() => ('')),
	headerText: errorHandling.invoke(() => (typeResolver.toString('Suffix'))),
	hasClickEvent: false,
	visible: errorHandling.invoke(() => (true)),
	staticText: null,
	cellDisplay: errorHandling.invoke(() => ('default')),
	cellAlignment: errorHandling.invoke(() => ('left'))
},
{
	name: errorHandling.invoke(() => ('EmailPromotion')),
	classes: errorHandling.invoke(() => ('')),
	headerText: errorHandling.invoke(() => (typeResolver.toString('Email Promotion'))),
	hasClickEvent: false,
	visible: errorHandling.invoke(() => (true)),
	staticText: null,
	cellDisplay: errorHandling.invoke(() => ('default')),
	cellAlignment: errorHandling.invoke(() => ('left'))
},
{
	name: errorHandling.invoke(() => ('AdditionalContactInfo')),
	classes: errorHandling.invoke(() => ('')),
	headerText: errorHandling.invoke(() => (typeResolver.toString('Additional Contact Info'))),
	hasClickEvent: false,
	visible: errorHandling.invoke(() => (true)),
	staticText: null,
	cellDisplay: errorHandling.invoke(() => ('default')),
	cellAlignment: errorHandling.invoke(() => ('left'))
},
{
	name: errorHandling.invoke(() => ('Demographics')),
	classes: errorHandling.invoke(() => ('')),
	headerText: errorHandling.invoke(() => (typeResolver.toString('Demographics'))),
	hasClickEvent: false,
	visible: errorHandling.invoke(() => (true)),
	staticText: null,
	cellDisplay: errorHandling.invoke(() => ('default')),
	cellAlignment: errorHandling.invoke(() => ('left'))
},
{
	name: errorHandling.invoke(() => ('rowguid')),
	classes: errorHandling.invoke(() => ('')),
	headerText: errorHandling.invoke(() => (typeResolver.toString('Rowguid'))),
	hasClickEvent: false,
	visible: errorHandling.invoke(() => (true)),
	staticText: null,
	cellDisplay: errorHandling.invoke(() => ('default')),
	cellAlignment: errorHandling.invoke(() => ('left'))
},
{
	name: errorHandling.invoke(() => ('ModifiedDate')),
	classes: errorHandling.invoke(() => ('')),
	headerText: errorHandling.invoke(() => (typeResolver.toString('Modified Date'))),
	hasClickEvent: false,
	visible: errorHandling.invoke(() => (true)),
	staticText: null,
	cellDisplay: errorHandling.invoke(() => ('default')),
	cellAlignment: errorHandling.invoke(() => ('left'))
}
],
			}
		},

		created() {
			const validationsStore = useValidationsStore();
			validationsStore.clearValidationsState();
		},

		async mounted() {
			

			await this.executeEvent({ handler: this.Page2_46Load, eventId: '9bfddf85-71c7-4036-9cb1-5d37b6ba950f' });

			const applicationStore = useApplicationStore();
			applicationStore.isAppBusy = false;
},

		watch: {
			$route(to, from) {
				if (to.path === from.path && !isEqual(to.query, from.query)) {
					location.reload();
				}
			}
		},

		methods: {
			...mapActions(useEventsStore, ['executeEvent']),

			async Button_46Click(logDebugInfo = true, logGroupId = null) {
	let scriptInstanceId = Math.floor(Math.random() * Date.now());
	
	if (import.meta.env.VITE_APP_DEBUG === 'true') {
	if (logDebugInfo) {
		if (logGroupId == null) {
		
		logGroupId = consoleLogGroupHelper.generateGroupId();
	}
	}
}
	let connectionId;
if (import.meta.env.VITE_APP_DEBUG === 'true') {
	if (logDebugInfo) {
		if (this.$debugLogger.state === signalR.HubConnectionState.Connected) {
			connectionId = await this.$debugLogger.invoke('GetConnectionId');
		}
	}
}
	
	let Button_46Click_values = {};
	
	
try {
	if (import.meta.env.VITE_APP_DEBUG === 'true') {
	if (logDebugInfo) {
		consoleLogGroupHelper.appendToGroup(logGroupId, consoleLogGroupHelper.TypeGroup, `Button.Click`);
	}
}
	
try {
	if (import.meta.env.VITE_APP_DEBUG === 'true') {
	if (logDebugInfo) {
		consoleLogGroupHelper.appendToGroup(logGroupId, consoleLogGroupHelper.TypeGroupCollapsed, 'NavigateToPage');
consoleLogGroupHelper.appendToGroup(logGroupId, consoleLogGroupHelper.TypeLog, `Destination: ${typeResolver.toString(await expressionHelper.evaluate(scriptInstanceId + '-147ac93d-c44a-4923-b124-2063b8bba1bb', () => { return `${'/Page1'}?param=`; }, logDebugInfo))}`);


	}
}

	

	navigation.browseTo(this.$router, navigation.getCompleteUrl(await expressionHelper.evaluate(scriptInstanceId + '-147ac93d-c44a-4923-b124-2063b8bba1bb', () => { return `${'/Page1'}?param=`; })), typeResolver.toBoolean(false));

} catch(error) {
	if (!error.breadcrumb) {
		error.breadcrumb = 'Button.Click > NavigateToPage';
	}

	consoleLogGroupHelper.appendToGroup(logGroupId, consoleLogGroupHelper.TypeError, error);
	throw error;
} finally {
	if (import.meta.env.VITE_APP_DEBUG === 'true') {
	if (logDebugInfo) {
		consoleLogGroupHelper.appendToGroup(logGroupId, consoleLogGroupHelper.TypeGroupEnd);
	}
}
}
} finally {
	if (import.meta.env.VITE_APP_DEBUG === 'true') {
	if (logDebugInfo) {
		consoleLogGroupHelper.appendToGroup(logGroupId, consoleLogGroupHelper.TypeGroupEnd);
	}
}
	if (import.meta.env.VITE_APP_DEBUG === 'true') {
	if (logDebugInfo) {
		consoleLogGroupHelper.closeGroup(logGroupId);
	}
}
}

	
},

			async Page2_46Load(logDebugInfo = true, logGroupId = null) {
	let scriptInstanceId = Math.floor(Math.random() * Date.now());
	
	if (import.meta.env.VITE_APP_DEBUG === 'true') {
	if (logDebugInfo) {
		if (logGroupId == null) {
		
		logGroupId = consoleLogGroupHelper.generateGroupId();
	}
	}
}
	let connectionId;
if (import.meta.env.VITE_APP_DEBUG === 'true') {
	if (logDebugInfo) {
		if (this.$debugLogger.state === signalR.HubConnectionState.Connected) {
			connectionId = await this.$debugLogger.invoke('GetConnectionId');
		}
	}
}
	
	let Page2_46Load_values = {};
	
	

	
}
		}
	};
</script>