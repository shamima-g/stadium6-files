<template>
	<DefaultTemplate v-bind="$props">
	<StackLayout>
<StadiumLabel
	:ref="`StartPage_Label`"
	:control-id="`StartPage_Label`"
	:text="LabelText"
	:visible="LabelVisible"
	:classes="LabelClasses"
/>
<StadiumButton
	:ref="`StartPage_Button1`"
	:control-id="`StartPage_Button1`"
	:text="Button1Text"
	:tooltip="Button1ToolTip"
	:visible="Button1Visible"
	:hasClickEvent="true"
	:classes="Button1Classes"
	@click="
	(doneCallback) =>
		executeEvent({
			handler: () => Button1_46Click(),
			eventId: '7c8d57d0-bb52-40e0-a479-cab3b7f8554d',
			doneCallback,
			controlIdsToValidate: []
		})
"
/>
</StackLayout>
<StackLayout>
<StadiumButton
	:ref="`StartPage_Button`"
	:control-id="`StartPage_Button`"
	:text="ButtonText"
	:tooltip="ButtonToolTip"
	:visible="ButtonVisible"
	:hasClickEvent="true"
	:classes="ButtonClasses"
	@click="
	(doneCallback) =>
		executeEvent({
			handler: () => Button_46Click(),
			eventId: '353288b2-9543-439f-8629-80cf91c1f992',
			doneCallback,
			controlIdsToValidate: []
		})
"
/>
</StackLayout>
<StackLayout>
<StadiumDataGrid
	:ref="`StartPage_DataGrid`"
	:control-id="`StartPage_DataGrid`"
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
	import StadiumLabel from '@/components/controls/StadiumLabel.vue';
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
		name: 'StartPage',

		inject: ['$http', '$notification', '$debugLogger', '$globalScripts'],

		components: {
			DefaultTemplate,
			StackLayout,
			StadiumLabel,
			StadiumButton,
			StadiumDataGrid
		},

		props: {
			settings: Object,
			loggedInUser: Object
		},

		data() {
			return {
				LabelClasses: errorHandling.invoke(() => ('control-container label-container')),
				LabelText: errorHandling.invoke(() => (typeResolver.toString(this.settings?.name))),
				LabelVisible: errorHandling.invoke(() => (typeResolver.toBoolean(true))),
				Button1Classes: errorHandling.invoke(() => ('control-container button-container')),
				Button1Text: errorHandling.invoke(() => (typeResolver.toString('test2'))),
				Button1ToolTip: errorHandling.invoke(() => (typeResolver.toString(undefined))),
				Button1Visible: errorHandling.invoke(() => (typeResolver.toBoolean(true))),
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
			

			await this.executeEvent({ handler: this.StartPage_46Load, eventId: '210901e7-cf71-4f3e-a2d9-2ba23b56b08e' });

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

			async Button1_46Click(logDebugInfo = true, logGroupId = null) {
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
	
	let Button1_46Click_values = {};
	
	
try {
	if (import.meta.env.VITE_APP_DEBUG === 'true') {
	if (logDebugInfo) {
		consoleLogGroupHelper.appendToGroup(logGroupId, consoleLogGroupHelper.TypeGroup, `Button1.Click`);
	}
}
	
try {
	if (import.meta.env.VITE_APP_DEBUG === 'true') {
	if (logDebugInfo) {
		consoleLogGroupHelper.appendToGroup(logGroupId, consoleLogGroupHelper.TypeGroupCollapsed, 'NavigateToPage');
consoleLogGroupHelper.appendToGroup(logGroupId, consoleLogGroupHelper.TypeLog, `Destination: ${typeResolver.toString(await expressionHelper.evaluate(scriptInstanceId + '-7e7f7a51-67ac-43cc-8aea-03efece639e1', () => { return `${'/Page2'}?tsts=10`; }, logDebugInfo))}`);


	}
}

	

	navigation.browseTo(this.$router, navigation.getCompleteUrl(await expressionHelper.evaluate(scriptInstanceId + '-7e7f7a51-67ac-43cc-8aea-03efece639e1', () => { return `${'/Page2'}?tsts=10`; })), typeResolver.toBoolean(false));

} catch(error) {
	if (!error.breadcrumb) {
		error.breadcrumb = 'Button1.Click > NavigateToPage';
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
consoleLogGroupHelper.appendToGroup(logGroupId, consoleLogGroupHelper.TypeLog, `Destination: ${typeResolver.toString(await expressionHelper.evaluate(scriptInstanceId + '-eced9938-e111-43a4-923e-1cdee29042a8', () => { return `${'/Page1'}?param=10`; }, logDebugInfo))}`);


	}
}

	

	navigation.browseTo(this.$router, navigation.getCompleteUrl(await expressionHelper.evaluate(scriptInstanceId + '-eced9938-e111-43a4-923e-1cdee29042a8', () => { return `${'/Page1'}?param=10`; })), typeResolver.toBoolean(true));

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

try {
	if (import.meta.env.VITE_APP_DEBUG === 'true') {
	if (logDebugInfo) {
		consoleLogGroupHelper.appendToGroup(logGroupId, consoleLogGroupHelper.TypeGroupCollapsed, 'NavigateToPage1');
consoleLogGroupHelper.appendToGroup(logGroupId, consoleLogGroupHelper.TypeLog, `Destination: ${typeResolver.toString(await expressionHelper.evaluate(scriptInstanceId + '-a06bcc8d-c4ec-405a-8bd9-7653ff788257', () => { return `${'/Page2'}?param=10`; }, logDebugInfo))}`);


	}
}

	

	navigation.browseTo(this.$router, navigation.getCompleteUrl(await expressionHelper.evaluate(scriptInstanceId + '-a06bcc8d-c4ec-405a-8bd9-7653ff788257', () => { return `${'/Page2'}?param=10`; })), typeResolver.toBoolean(false));

} catch(error) {
	if (!error.breadcrumb) {
		error.breadcrumb = 'Button.Click > NavigateToPage1';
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

			async StartPage_46Load(logDebugInfo = true, logGroupId = null) {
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
	
	let StartPage_46Load_values = {};
	
	
try {
	if (import.meta.env.VITE_APP_DEBUG === 'true') {
	if (logDebugInfo) {
		consoleLogGroupHelper.appendToGroup(logGroupId, consoleLogGroupHelper.TypeGroup, `StartPage.Load`);
	}
}
	
try {
	if (import.meta.env.VITE_APP_DEBUG === 'true') {
	if (logDebugInfo) {
		consoleLogGroupHelper.appendToGroup(logGroupId, consoleLogGroupHelper.TypeGroupCollapsed, 'AdventureWorks2019_Query');
consoleLogGroupHelper.appendToGroup(logGroupId, consoleLogGroupHelper.TypeLog, `Connector: Connectors.AdventureWorks2019.Query`);


	}
}

	StartPage_46Load_values["AdventureWorks2019_Query"] = {
	"FirstResult": { "BusinessEntityID": 0,
    "PersonType": typeResolver.toString(''),
    "NameStyle": typeResolver.toBoolean(false),
    "Title": typeResolver.toString(''),
    "FirstName": typeResolver.toString(''),
    "MiddleName": typeResolver.toString(''),
    "LastName": typeResolver.toString(''),
    "Suffix": typeResolver.toString(''),
    "EmailPromotion": 0,
    "AdditionalContactInfo": typeResolver.toString(''),
    "Demographics": typeResolver.toString(''),
    "rowguid": typeResolver.toString(''),
    "ModifiedDate": undefined
},
    "Results": []
};

	let connectorResult = await this.$http.post('api/Documents/Pages/StartPage/StartPage_46Load_46AdventureWorks2019_95Query', {
	connectionId: logDebugInfo ? connectionId : null,
logGroupId: logGroupId ? logGroupId : null
});

if (connectorResult.results.length > 0) StartPage_46Load_values["AdventureWorks2019_Query"]["FirstResult"] = connectorResult.results[0];
StartPage_46Load_values["AdventureWorks2019_Query"]["Results"] = connectorResult.results;

} catch(error) {
	if (!error.breadcrumb) {
		error.breadcrumb = 'StartPage.Load > AdventureWorks2019_Query';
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

try {
	if (import.meta.env.VITE_APP_DEBUG === 'true') {
	if (logDebugInfo) {
		consoleLogGroupHelper.appendToGroup(logGroupId, consoleLogGroupHelper.TypeGroupCollapsed, 'SetValue');
consoleLogGroupHelper.appendToGroup(logGroupId, consoleLogGroupHelper.TypeLog, `Target: DataGrid.Data
Value: ${typeResolver.toString(typeResolver.toArray(StartPage_46Load_values["AdventureWorks2019_Query"]["Results"]))}`);


	}
}

	

	this.DataGridData = typesHelper.coerceListForType('Object', [], typeResolver.toArray(StartPage_46Load_values["AdventureWorks2019_Query"]["Results"]));

} catch(error) {
	if (!error.breadcrumb) {
		error.breadcrumb = 'StartPage.Load > SetValue';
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

	
}
		}
	};
</script>