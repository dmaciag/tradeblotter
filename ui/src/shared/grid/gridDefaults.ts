// Theme and column behaviour shared by every grid.
import {
  AllCommunityModule,
  colorSchemeDark,
  ModuleRegistry,
  themeQuartz,
  type ColDef,
} from 'ag-grid-community'
import ColumnHeader from './ColumnHeader.vue'

ModuleRegistry.registerModules([AllCommunityModule])

export const darkTheme = themeQuartz.withPart(colorSchemeDark).withParams({
  backgroundColor: '#1b3467',
  headerBackgroundColor: '#264682',
  borderColor: '#365490',
  cellHorizontalPadding: 8, // room for each header's name and icon
  headerTextColor: '#c3d4f7',
  headerColumnResizeHandleColor: 'transparent',
  chromeBackgroundColor: '#1e3a6e', // filter popups
})

export const defaultColDef: ColDef = {
  flex: 1,
  minWidth: 80,
  cellStyle: { textAlign: 'center' },
  headerComponent: ColumnHeader, // name, plus an icon to sort or filter
  sortable: true,
  filter: true,
  resizable: true,
}
